using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Net.Http.Json;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapService : IRoadmapService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _geminiApiKey;
        private readonly string _geminiModelName;
        private readonly IRoadmapExamService _roadmapExamService;

        public RoadmapService(IUnitOfWork unitOfWork, HttpClient httpClient,
            IConfiguration configuration, IOptions<GeminiSettings> geminiSettings,
            IRoadmapExamService roadmapExamService)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
            _configuration = configuration;
            _geminiApiKey = geminiSettings.Value.ApiKey;
            _geminiModelName = geminiSettings.Value.ModelName;
            _roadmapExamService = roadmapExamService;
        }

        public async Task<GeneralResult> GenerateAndSaveRoadmapAsync(string studentId, int categoryId, int historyId)
        {
            try
            {
                var report = await _unitOfWork.ExamPerformanceReportRepository.GetByHistoryIdAsync(historyId);
                if (report == null) return GeneralResult.NotFoundResult("Performance report not found.");

                var roadmapData = await GetRoadmapFromAI(report.ReportJson);
                if (roadmapData == null) throw new InvalidOperationException("Failed to generate roadmap via AI.");

                await EnrichWithCourseSuggestions(roadmapData.RecommendedRoadmap, categoryId, studentId);

                foreach (var step in roadmapData.RecommendedRoadmap)
                {
                    var platformCourse = step.SuggestedCourses.FirstOrDefault(c => c.IsFromPlatform);
                    if (platformCourse != null && platformCourse.CourseId.HasValue)
                    {
                        step.PhaseType = "Learning";
                        step.RequiredCourseId = platformCourse.CourseId.Value;
                    }
                    else
                    {
                        step.PhaseType = "Exam";
                    }
                    step.PhaseStatus = "Locked";
                }

                await _unitOfWork.RoadmapRepository.ArchiveStudentRoadmapsAsync(studentId, categoryId);

                string safeSummary = roadmapData.AnalyticalSummary ?? "Custom Path";
                string roadmapTitle = $"Personalized learning path for: {safeSummary.Substring(0, Math.Min(50, safeSummary.Length))}";

                _unitOfWork.RoadmapRepository.Create(new StudentRoadmap
                {
                    StudentId = studentId,
                    CategoryId = categoryId,
                    Title = roadmapTitle,
                    RoadmapStepsJson = JsonSerializer.Serialize(roadmapData.RecommendedRoadmap),
                    CreatedAt = DateTime.UtcNow
                });

                await _unitOfWork.SaveChangesAsync();

                var savedRoadmap = await _unitOfWork.RoadmapRepository
                    .GetByStudentAndCategoryAsync(studentId, categoryId);

                if (savedRoadmap != null)
                {
                    var firstStep = roadmapData.RecommendedRoadmap.FirstOrDefault();
                    if (firstStep != null)
                    {
                        var existingLog = await _unitOfWork.RoadmapActivityLogRepository
                            .FirstOrDefaultAsync(l => l.RoadmapId == savedRoadmap.Id
                                && l.PhaseNumber == firstStep.StepNumber
                                && l.StudentId == studentId);
                        if (existingLog == null)
                        {
                            _unitOfWork.RoadmapActivityLogRepository.Create(new RoadmapActivityLog
                            {
                                StudentId = studentId,
                                RoadmapId = savedRoadmap.Id,
                                PhaseNumber = firstStep.StepNumber,
                                ActionTaken = "Available",
                                Timestamp = DateTime.UtcNow,
                                CreatedAt = DateTime.UtcNow
                            });
                        }
                    }

                    var examPhases = roadmapData.RecommendedRoadmap
                        .Where(s => s.PhaseType == "Exam")
                        .Select(s => (phaseNumber: s.StepNumber,
                                      topics: s.SpecificTopics.Concat(s.RecommendedKeywords).Distinct().ToList()))
                        .Where(p => p.topics.Count > 0)
                        .ToList();

                    if (examPhases.Any())
                    {
                        var result = await _roadmapExamService.GenerateAllPhaseExamsAsync(
                            savedRoadmap.Id, studentId, categoryId, examPhases);
                        if (!result.Success)
                            throw new InvalidOperationException(result.Message);
                    }
                }

                return GeneralResult.SuccessResult("Learning path generated successfully.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error generating roadmap: {ex.Message}", ex);
            }
        }

        public async Task<GeneralResult> UpdateRoadmapProgressAsync(string studentId, int roadmapId, int phaseNumber, string action, string? reason)
        {
            try
            {
                var roadmap = await _unitOfWork.RoadmapRepository.GetByIdAsync(roadmapId);
                if (roadmap == null) return GeneralResult.NotFoundResult("Roadmap not found.");

                var existingLog = await _unitOfWork.RoadmapActivityLogRepository
                    .FirstOrDefaultAsync(l => l.RoadmapId == roadmapId
                                           && l.PhaseNumber == phaseNumber
                                           && l.StudentId == studentId,
                                        trackChanges: true);

                if (existingLog != null)
                {
                    existingLog.ActionTaken = action;
                    existingLog.Reason = reason;
                    existingLog.Timestamp = DateTime.UtcNow;
                }
                else
                {
                    _unitOfWork.RoadmapActivityLogRepository.Create(new RoadmapActivityLog
                    {
                        StudentId = studentId,
                        RoadmapId = roadmapId,
                        PhaseNumber = phaseNumber,
                        ActionTaken = action,
                        Reason = reason,
                        Timestamp = DateTime.UtcNow
                    });
                }

                roadmap.LastAccessedAt = DateTime.UtcNow;
                await _unitOfWork.SaveChangesAsync();

                return GeneralResult.SuccessResult("Progress updated successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error updating progress: {ex.Message}");
            }
        }

        public async Task<GeneralResult<RoadmapDisplayDto>> GetRoadmapForDisplayAsync(string studentId)
        {
            try
            {
                var roadmap = await _unitOfWork.RoadmapRepository.GetLatestActiveByStudentAsync(studentId);
                if (roadmap == null) return GeneralResult<RoadmapDisplayDto>.NotFoundResult("No learning path found.");

                var steps = JsonSerializer.Deserialize<List<RoadmapStepDto>>(roadmap.RoadmapStepsJson) ?? new();

                // Re-enrich with fresh cart/wishlist state on every read
                await EnrichWithCourseSuggestions(steps, roadmap.CategoryId, studentId);

                // Last exam score
                var examHistories = await _unitOfWork.ExamHistoryRepository.GetStudentExamHistoryAsync(studentId);
                var lastExam = examHistories.FirstOrDefault();

                // Student level
                var profiles = await _unitOfWork.StudentProfiles
                    .GetAllGenericAsync(sp => sp.StudentId == studentId);
                var profile = profiles.FirstOrDefault();

                var dto = await BuildRoadmapDisplayDto(roadmap, steps, lastExam, profile);

                return GeneralResult<RoadmapDisplayDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return GeneralResult<RoadmapDisplayDto>.FailResult($"Error retrieving learning path: {ex.Message}");
            }
        }

        public async Task<GeneralResult<RoadmapDisplayDto>> GetRoadmapByIdAsync(int roadmapId, string studentId)
        {
            try
            {
                var roadmap = await _unitOfWork.RoadmapRepository.GetByIdAsync(roadmapId);
                if (roadmap == null || roadmap.StudentId != studentId)
                    return GeneralResult<RoadmapDisplayDto>.NotFoundResult("Roadmap not found.");

                var steps = JsonSerializer.Deserialize<List<RoadmapStepDto>>(roadmap.RoadmapStepsJson) ?? new();
                await EnrichWithCourseSuggestions(steps, roadmap.CategoryId, studentId);

                var examHistories = await _unitOfWork.ExamHistoryRepository.GetStudentExamHistoryAsync(studentId);
                var lastExam = examHistories.FirstOrDefault();

                var profiles = await _unitOfWork.StudentProfiles
                    .GetAllGenericAsync(sp => sp.StudentId == studentId);
                var profile = profiles.FirstOrDefault();

                var dto = await BuildRoadmapDisplayDto(roadmap, steps, lastExam, profile);

                return GeneralResult<RoadmapDisplayDto>.SuccessResult(dto);
            }
            catch (Exception ex)
            {
                return GeneralResult<RoadmapDisplayDto>.FailResult($"Error retrieving roadmap: {ex.Message}");
            }
        }

        private async Task<RoadmapDisplayDto> BuildRoadmapDisplayDto(StudentRoadmap roadmap, List<RoadmapStepDto> steps, StudentExamHistory? lastExam, StudentProfile? profile)
        {
            var phaseExams = await _unitOfWork.RoadmapPhaseExamRepository.GetByRoadmapIdAsync(roadmap.Id);
            var examByPhase = phaseExams.ToDictionary(e => e.PhaseNumber, e => e);

            var activityLogs = await _unitOfWork.RoadmapActivityLogRepository
                .GetAllGenericAsync(l => l.RoadmapId == roadmap.Id && l.StudentId == roadmap.StudentId);
            var logByPhase = activityLogs.ToDictionary(l => l.PhaseNumber, l => l);

            int completedCount = 0;
            bool anyAvailable = false;

            foreach (var step in steps)
            {
                if (step.PhaseType == "FinalExam")
                {
                    var finalExam = phaseExams.FirstOrDefault(e => e.ExamType == "Final");
                    if (finalExam != null)
                        step.PhaseStatus = finalExam.IsPassed ? "Completed" : finalExam.Score != null ? "Failed" : "Available";
                    else
                        step.PhaseStatus = "Locked";
                    continue;
                }

                if (logByPhase.TryGetValue(step.StepNumber, out var log))
                {
                    if (log.ActionTaken == "Completed")
                    {
                        step.PhaseStatus = "Completed";
                        completedCount++;
                        continue;
                    }
                    if (log.ActionTaken == "Available")
                    {
                        step.PhaseStatus = "Available";
                        anyAvailable = true;
                        continue;
                    }
                }

                if (examByPhase.TryGetValue(step.StepNumber, out var exam))
                {
                    if (exam.IsPassed)
                    {
                        step.PhaseStatus = "Completed";
                        completedCount++;
                        continue;
                    }
                    if (exam.Score != null)
                    {
                        step.PhaseStatus = "Failed";
                        continue;
                    }
                }

                step.PhaseStatus = "Locked";
            }

            if (!anyAvailable)
            {
                var firstStep = steps.FirstOrDefault(s => s.PhaseStatus == "Locked" && s.PhaseType != "FinalExam");
                if (firstStep != null)
                    firstStep.PhaseStatus = "Available";
            }

            bool allPhasesCompleted = steps.Where(s => s.PhaseType != "FinalExam").All(s => s.PhaseStatus == "Completed");
            string finalExamStatus = "Locked";

            if (allPhasesCompleted)
            {
                var finalExam = phaseExams.FirstOrDefault(e => e.ExamType == "Final");
                if (finalExam != null)
                {
                    finalExamStatus = finalExam.IsPassed ? "Passed"
                        : finalExam.Score != null ? "Failed"
                        : "Available";
                }
                else
                {
                    finalExamStatus = "Available";
                }
            }

            return new RoadmapDisplayDto
            {
                Id = roadmap.Id,
                Title = roadmap.Title,
                Steps = steps,
                IsCompleted = roadmap.IsCompleted,
                LastExamScore = lastExam?.ScorePercentage,
                StudentLevel = profile?.AdaptiveLevel ?? "Beginner",
                AllPhasesCompleted = allPhasesCompleted,
                FinalExamStatus = finalExamStatus
            };
        }

        public async Task<GeneralResult<List<RoadmapListItemDto>>> GetStudentRoadmapsAsync(string studentId)
        {
            try
            {
                var roadmaps = (await _unitOfWork.RoadmapRepository
                    .GetAllGenericAsync(r => r.StudentId == studentId && !r.IsArchived)).ToList();

                if (roadmaps.Count == 0)
                    return GeneralResult<List<RoadmapListItemDto>>.SuccessResult(new List<RoadmapListItemDto>(), "No roadmaps found.");

                var latestPerCategory = roadmaps
                    .GroupBy(r => r.CategoryId)
                    .Select(g => g.OrderByDescending(r => r.CreatedAt).First())
                    .ToList();

                var categoryIds = latestPerCategory.Select(r => r.CategoryId).Distinct().ToList();
                var categories = await _unitOfWork.Categories
                    .GetAllGenericAsync(c => categoryIds.Contains(c.Id));
                var categoryDict = categories.ToDictionary(c => c.Id, c => c.Name);

                var logs = await _unitOfWork.RoadmapActivityLogRepository
                    .GetAllGenericAsync(l => l.StudentId == studentId);
                var logsGrouped = logs.GroupBy(l => l.RoadmapId)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var dtos = latestPerCategory.OrderByDescending(r => r.CreatedAt).Select(r =>
                {
                    var steps = JsonSerializer.Deserialize<List<RoadmapStepDto>>(r.RoadmapStepsJson);
                    var totalPhases = steps?.Count ?? 0;

                    var completedPhases = 0;
                    if (logsGrouped.TryGetValue(r.Id, out var roadmapLogs))
                        completedPhases = roadmapLogs.Count(l => l.ActionTaken == "Completed");

                    var progress = totalPhases > 0
                        ? Math.Round((double)completedPhases / totalPhases * 100, 1)
                        : 0.0;

                    return new RoadmapListItemDto
                    {
                        Id = r.Id,
                        Title = r.Title,
                        CategoryId = r.CategoryId,
                        CategoryName = categoryDict.GetValueOrDefault(r.CategoryId, "Unknown"),
                        IsCompleted = r.IsCompleted,
                        IsArchived = r.IsArchived,
                        ProgressPercentage = progress,
                        TotalPhases = totalPhases,
                        CompletedPhases = completedPhases,
                        LastAccessedAt = r.LastAccessedAt,
                        CreatedAt = r.CreatedAt
                    };
                }).ToList();

                return GeneralResult<List<RoadmapListItemDto>>.SuccessResult(dtos);
            }
            catch (Exception ex)
            {
                return GeneralResult<List<RoadmapListItemDto>>.FailResult($"Error retrieving roadmaps: {ex.Message}");
            }
        }

        private async Task<RoadmapResultDto?> GetRoadmapFromAI(string reportJson)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";

            string prompt = $@"Based on this student's performance analysis: {reportJson}.
                    Generate a personalized learning roadmap that addresses their specific weaknesses and builds on their strengths.
                    Return ONLY a valid raw JSON object strictly matching this exact structure:
                    {{
                      ""AnalyticalSummary"": ""string"",
                      ""Strengths"": [""string""],
                      ""Weaknesses"": [""string""],
                      ""RecommendedRoadmap"": [
                        {{
                          ""StepNumber"": 1,
                          ""PhaseName"": ""string"",
                          ""Objective"": ""string"",
                          ""EstimatedTimeInHours"": 10,
                          ""SpecificTopics"": [""string""],
                          ""LearningAdvice"": ""string"",
                          ""RecommendedKeywords"": [""string""]
                        }}
                      ]
                    }}
                    IMPORTANT: Return ONLY the raw JSON. Do not include markdown tags like ```json.";

            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var response = await _httpClient.PostAsJsonAsync(url, requestBody);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API error: {response.StatusCode}");

            var responseString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseString);
            var rawText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content").GetProperty("parts")[0].GetProperty("text").GetString()?.Trim();

            var cleanJson = rawText?.Replace("```json", "").Replace("```", "").Trim();

            return JsonSerializer.Deserialize<RoadmapResultDto>(cleanJson!, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        private async Task EnrichWithCourseSuggestions(List<RoadmapStepDto> steps, int categoryId, string studentId)
        {
            var searchUrlTemplate = _configuration["ExternalSearchUrlTemplate"]
                ?? "https://devdocs.io/#q={0}";

            // Pre-fetch cart & wishlist IDs for this student
            var cartCourseIds = (await _unitOfWork.StudentCarts
                .GetAllGenericAsync(sc => sc.StudentId == studentId))
                .Select(sc => sc.CourseId)
                .ToHashSet();

            var wishlistCourseIds = (await _unitOfWork.StudentWishlists
                .GetAllGenericAsync(sw => sw.StudentId == studentId))
                .Select(sw => sw.CourseId)
                .ToHashSet();

            foreach (var step in steps)
            {
                var keywords = step.SpecificTopics
                    .Concat(step.RecommendedKeywords)
                    .Distinct()
                    .ToList();

                var matchedCourses = await _unitOfWork.Courses
                    .SearchByCategoryAndKeywordsAsync(categoryId, keywords);

                // Pick the best matching course for this step
                var bestMatch = matchedCourses
                    .OrderByDescending(c => keywords.Count(k =>
                        c.Title.Contains(k, StringComparison.OrdinalIgnoreCase)))
                    .FirstOrDefault();

                if (bestMatch != null)
                {
                    var lecturesCount = bestMatch.Modules?.Sum(m => m.Lectures?.Count ?? 0) ?? 0;
                    var totalHours = bestMatch.TotalDurationInMinutes / 60.0;
                    var currency = "L. E";

                    step.SuggestedCourses = new List<CourseSuggestionDto>
                    {
                        new CourseSuggestionDto
                        {
                            CourseId = bestMatch.Id,
                            Title = bestMatch.Title,
                            AuthorLabel = "By",
                            AuthorName = bestMatch.Instructor != null ? $"{bestMatch.Instructor.FirstName} {bestMatch.Instructor.LastName}" : null,
                            Description = bestMatch.Description,
                            ImageUrl = bestMatch.ImageUrl,
                            Views = $"{bestMatch.ViewCount:N0} Views",
                            LecturesCount = $"{lecturesCount} lectures",
                            TotalHours = $"{(int)totalHours} total hours",
                            Rating = bestMatch.AverageRating > 0 ? bestMatch.AverageRating : null,
                            OriginalPrice = bestMatch.OriginalPrice.HasValue
                                ? $"{currency} {bestMatch.OriginalPrice.Value:F2}"
                                : null,
                            Price = $"{currency} {bestMatch.Price:F2}",
                            InCart = cartCourseIds.Contains(bestMatch.Id),
                            Saved = wishlistCourseIds.Contains(bestMatch.Id),
                            IsFromPlatform = true
                        }
                    };
                }
                else
                {
                    step.SuggestedCourses = new List<CourseSuggestionDto>
                    {
                        new CourseSuggestionDto
                        {
                            Title = step.PhaseName,
                            IsFromPlatform = false,
                            ExternalLink = string.Format(searchUrlTemplate, Uri.EscapeDataString(step.PhaseName))
                        }
                    };

                    var externalUrl = string.Format(searchUrlTemplate, Uri.EscapeDataString(step.PhaseName));
                    var existingSource = await _unitOfWork.AiSources
                        .FirstOrDefaultAsync(s => s.TopicName == step.PhaseName, trackChanges: true);

                    if (existingSource != null)
                    {
                        existingSource.Requests++;
                        existingSource.Roadmaps++;
                    }
                    else
                    {
                        _unitOfWork.AiSources.Create(new AiSource
                        {
                            TopicName = step.PhaseName,
                            SourceName = "Auto-detected",
                            SourceUrl = externalUrl,
                            Requests = 1,
                            Roadmaps = 1,
                            SourceType = "Educational"
                        });
                    }
                }
            }
        }
    }
}
