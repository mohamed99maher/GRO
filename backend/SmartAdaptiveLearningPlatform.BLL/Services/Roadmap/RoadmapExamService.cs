using Microsoft.Extensions.Options;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapExamService : IRoadmapExamService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;
        private readonly string _geminiApiKey;
        private readonly string _geminiModelName;

        public RoadmapExamService(IUnitOfWork unitOfWork, HttpClient httpClient, IOptions<GeminiSettings> geminiSettings)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
            _geminiApiKey = geminiSettings.Value.ApiKey;
            _geminiModelName = geminiSettings.Value.ModelName;
        }

        public async Task<GeneralResult> GeneratePhaseExamAsync(int roadmapId, int phaseNumber, string studentId, int categoryId, List<string> topics)
        {
            try
            {
                var questions = await GenerateAiQuestions(topics, categoryId);
                if (questions.Count == 0)
                    return GeneralResult.FailResult("Failed to parse exam questions from AI response.");

                var batchId = Guid.NewGuid();
                foreach (var q in questions)
                {
                    _unitOfWork.GeneratedExamQuestionRepository.Create(new GeneratedExamQuestion
                    {
                        StudentId = studentId,
                        BatchId = batchId,
                        CategoryId = categoryId,
                        Topic = topics.FirstOrDefault() ?? "General",
                        QuestionText = q.QuestionText,
                        OptionsJson = q.OptionsJson,
                        CorrectAnswer = q.CorrectAnswer,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _unitOfWork.RoadmapPhaseExamRepository.Create(new RoadmapPhaseExam
                {
                    RoadmapId = roadmapId,
                    PhaseNumber = phaseNumber,
                    ExamType = "Topic",
                    BatchId = batchId,
                    TopicKeywordsJson = JsonSerializer.Serialize(topics),
                    CreatedAt = DateTime.UtcNow
                });

                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.SuccessResult("Phase exam generated successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error generating phase exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult> GenerateCourseExamAsync(int roadmapId, int phaseNumber, string studentId, int categoryId, int courseId)
        {
            try
            {
                var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
                if (course == null)
                    return GeneralResult.FailResult("Course not found.");

                var topics = new List<string> { course.Title };
                var questions = await GenerateAiQuestions(topics, categoryId);
                if (questions.Count == 0)
                    return GeneralResult.FailResult("Failed to parse course exam questions from AI response.");

                var batchId = Guid.NewGuid();
                foreach (var q in questions)
                {
                    _unitOfWork.GeneratedExamQuestionRepository.Create(new GeneratedExamQuestion
                    {
                        StudentId = studentId,
                        BatchId = batchId,
                        CategoryId = categoryId,
                        Topic = course.Title,
                        QuestionText = q.QuestionText,
                        OptionsJson = q.OptionsJson,
                        CorrectAnswer = q.CorrectAnswer,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                _unitOfWork.RoadmapPhaseExamRepository.Create(new RoadmapPhaseExam
                {
                    RoadmapId = roadmapId,
                    PhaseNumber = phaseNumber,
                    ExamType = "Course",
                    BatchId = batchId,
                    CourseId = courseId,
                    CreatedAt = DateTime.UtcNow
                });

                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.SuccessResult("Course exam generated successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error generating course exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult> GenerateFinalExamAsync(int roadmapId, string studentId)
        {
            try
            {
                var roadmap = await _unitOfWork.RoadmapRepository.GetByIdAsync(roadmapId);
                if (roadmap == null)
                    return GeneralResult.FailResult("Roadmap not found.");

                var steps = JsonSerializer.Deserialize<List<RoadmapStepDto>>(roadmap.RoadmapStepsJson);
                if (steps == null || steps.Count == 0)
                    return GeneralResult.FailResult("No roadmap steps found.");

                var allTopics = steps.SelectMany(s => s.SpecificTopics)
                    .Concat(steps.SelectMany(s => s.RecommendedKeywords))
                    .Distinct()
                    .ToList();

                var questions = await GenerateAiQuestions(allTopics, roadmap.CategoryId);
                if (questions.Count == 0)
                    return GeneralResult.FailResult("Failed to parse final exam questions from AI response.");

                var batchId = Guid.NewGuid();
                foreach (var q in questions)
                {
                    _unitOfWork.GeneratedExamQuestionRepository.Create(new GeneratedExamQuestion
                    {
                        StudentId = studentId,
                        BatchId = batchId,
                        CategoryId = roadmap.CategoryId,
                        Topic = "Final Exam",
                        QuestionText = q.QuestionText,
                        OptionsJson = q.OptionsJson,
                        CorrectAnswer = q.CorrectAnswer,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                var existingFinal = await _unitOfWork.RoadmapPhaseExamRepository
                    .FirstOrDefaultAsync(e => e.RoadmapId == roadmapId && e.ExamType == "Final");
                if (existingFinal != null)
                {
                    existingFinal.BatchId = batchId;
                    existingFinal.Score = null;
                    existingFinal.IsPassed = false;
                    existingFinal.CompletedAt = null;
                }
                else
                {
                    _unitOfWork.RoadmapPhaseExamRepository.Create(new RoadmapPhaseExam
                    {
                        RoadmapId = roadmapId,
                        PhaseNumber = steps.Max(s => s.StepNumber) + 1,
                        ExamType = "Final",
                        BatchId = batchId,
                        TopicKeywordsJson = JsonSerializer.Serialize(allTopics),
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.SuccessResult("Final exam generated successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error generating final exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult<PhaseExamResultDto>> SubmitPhaseExamAsync(PhaseExamSubmissionDto submission, string studentId)
        {
            try
            {
                var phaseExam = await _unitOfWork.RoadmapPhaseExamRepository
                    .GetByRoadmapAndPhaseAsync(submission.RoadmapId, submission.PhaseNumber);
                if (phaseExam == null)
                    return GeneralResult<PhaseExamResultDto>.NotFoundResult("Phase exam not found.");
                if (phaseExam.IsPassed)
                    return GeneralResult<PhaseExamResultDto>.FailResult("Phase exam already passed.");

                return await GradeAndSaveExamAsync(submission.BatchId, submission.RoadmapId, submission.PhaseNumber, phaseExam.ExamType, studentId, submission.Answers);
            }
            catch (Exception ex)
            {
                return GeneralResult<PhaseExamResultDto>.FailResult($"Error submitting phase exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult<PhaseExamResultDto>> SubmitFinalExamAsync(PhaseExamSubmissionDto submission, string studentId)
        {
            try
            {
                var finalExam = await _unitOfWork.RoadmapPhaseExamRepository
                    .FirstOrDefaultAsync(e => e.RoadmapId == submission.RoadmapId && e.ExamType == "Final");
                if (finalExam == null)
                    return GeneralResult<PhaseExamResultDto>.NotFoundResult("Final exam not found.");
                if (finalExam.IsPassed)
                    return GeneralResult<PhaseExamResultDto>.FailResult("Final exam already passed.");

                return await GradeAndSaveExamAsync(submission.BatchId, submission.RoadmapId, finalExam.PhaseNumber, "Final", studentId, submission.Answers);
            }
            catch (Exception ex)
            {
                return GeneralResult<PhaseExamResultDto>.FailResult($"Error submitting final exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetPhaseExamQuestionsAsync(int roadmapId, int phaseNumber)
        {
            try
            {
                var phaseExam = await _unitOfWork.RoadmapPhaseExamRepository
                    .GetByRoadmapAndPhaseAsync(roadmapId, phaseNumber);
                if (phaseExam == null)
                    return GeneralResult<List<DiagnosticExamQuestionDto>>.NotFoundResult("Phase exam not found.");

                var questions = await _unitOfWork.GeneratedExamQuestionRepository.GetByBatchIdAsync(phaseExam.BatchId);
                if (questions == null || questions.Count == 0)
                    return GeneralResult<List<DiagnosticExamQuestionDto>>.NotFoundResult("No questions found for this exam.");

                var result = questions.Select(q => new DiagnosticExamQuestionDto
                {
                    Id = q.Id,
                    BatchId = q.BatchId,
                    Topic = q.Topic,
                    QuestionText = q.QuestionText,
                    Options = JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? new()
                }).ToList();

                return GeneralResult<List<DiagnosticExamQuestionDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return GeneralResult<List<DiagnosticExamQuestionDto>>.FailResult($"Error retrieving phase exam: {ex.Message}");
            }
        }

        public async Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetFinalExamQuestionsAsync(int roadmapId)
        {
            try
            {
                var finalExam = await _unitOfWork.RoadmapPhaseExamRepository
                    .FirstOrDefaultAsync(e => e.RoadmapId == roadmapId && e.ExamType == "Final");
                if (finalExam == null)
                    return GeneralResult<List<DiagnosticExamQuestionDto>>.NotFoundResult("Final exam not found.");

                var questions = await _unitOfWork.GeneratedExamQuestionRepository.GetByBatchIdAsync(finalExam.BatchId);
                if (questions == null || questions.Count == 0)
                    return GeneralResult<List<DiagnosticExamQuestionDto>>.NotFoundResult("No questions found for the final exam.");

                var result = questions.Select(q => new DiagnosticExamQuestionDto
                {
                    Id = q.Id,
                    BatchId = q.BatchId,
                    Topic = q.Topic,
                    QuestionText = q.QuestionText,
                    Options = JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? new()
                }).ToList();

                return GeneralResult<List<DiagnosticExamQuestionDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return GeneralResult<List<DiagnosticExamQuestionDto>>.FailResult($"Error retrieving final exam: {ex.Message}");
            }
        }

        private async Task<GeneralResult<PhaseExamResultDto>> GradeAndSaveExamAsync(Guid batchId, int roadmapId, int phaseNumber, string examType, string studentId, List<StudentAnswerDto> answers)
        {
            var questions = await _unitOfWork.GeneratedExamQuestionRepository.GetByBatchIdAsync(batchId);
            if (questions == null || questions.Count == 0)
                return GeneralResult<PhaseExamResultDto>.NotFoundResult("No questions found for this exam.");

            var duplicateQuestions = answers.GroupBy(a => a.QuestionId).Where(g => g.Count() > 1);
            if (duplicateQuestions.Any())
                return GeneralResult<PhaseExamResultDto>.FailResult("Multiple answers submitted for the same question.");

            int correctCount = 0;
            var detailedResults = new List<QuestionResultDto>();

            foreach (var answer in answers)
            {
                var question = questions.FirstOrDefault(q => q.Id == answer.QuestionId);
                if (question != null)
                {
                    bool isCorrect = string.Equals(question.CorrectAnswer.Trim(), answer.SelectedAnswerText.Trim(), StringComparison.OrdinalIgnoreCase);
                    if (isCorrect) correctCount++;

                    detailedResults.Add(new QuestionResultDto
                    {
                        QuestionId = question.Id,
                        QuestionText = question.QuestionText,
                        SelectedAnswer = answer.SelectedAnswerText,
                        CorrectAnswer = question.CorrectAnswer,
                        IsCorrect = isCorrect
                    });
                }
            }

            double scorePercentage = questions.Count > 0 ? (double)correctCount / questions.Count * 100 : 0;
            bool isPassed = scorePercentage >= 50;

            var phaseExam = await _unitOfWork.RoadmapPhaseExamRepository
                .FirstOrDefaultAsync(e => e.RoadmapId == roadmapId && e.PhaseNumber == phaseNumber && e.ExamType == examType, trackChanges: true);
            if (phaseExam != null)
            {
                phaseExam.IsPassed = isPassed;
                phaseExam.Score = scorePercentage;
                phaseExam.CompletedAt = DateTime.UtcNow;
            }

            foreach (var question in questions)
            {
                question.IsCompleted = true;
            }

            if (isPassed)
            {
                var existingLog = await _unitOfWork.RoadmapActivityLogRepository
                    .FirstOrDefaultAsync(l => l.RoadmapId == roadmapId && l.PhaseNumber == phaseNumber && l.StudentId == studentId, trackChanges: true);
                if (existingLog != null)
                {
                    existingLog.ActionTaken = "Completed";
                    existingLog.Timestamp = DateTime.UtcNow;
                }
                else
                {
                    _unitOfWork.RoadmapActivityLogRepository.Create(new RoadmapActivityLog
                    {
                        StudentId = studentId,
                        RoadmapId = roadmapId,
                        PhaseNumber = phaseNumber,
                        ActionTaken = "Completed",
                        Timestamp = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                if (examType == "Final")
                {
                    var roadmap = await _unitOfWork.RoadmapRepository.GetByIdAsync(roadmapId);
                    if (roadmap != null)
                    {
                        roadmap.IsCompleted = true;
                    }
                }
            }

            await _unitOfWork.SaveChangesAsync();

            return GeneralResult<PhaseExamResultDto>.SuccessResult(new PhaseExamResultDto
            {
                TotalQuestions = questions.Count,
                CorrectAnswers = correctCount,
                ScorePercentage = scorePercentage,
                IsPassed = isPassed,
                Message = isPassed
                    ? (examType == "Final" ? "Congratulations! You passed the final exam!" : "Phase exam passed!")
                    : "Exam not passed. Score below 50%. Please review and try again.",
                Results = detailedResults
            });
        }

        private async Task<List<GeminiQuestionDto>> GenerateAiQuestions(List<string> topics, int categoryId)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";
            string topicsString = string.Join(", ", topics);

            string prompt = $@"Generate 10 multiple-choice questions for topics: [{topicsString}]. Category ID: {categoryId}.
                             Return ONLY raw JSON array. Structure:
                             [{{""QuestionText"":""string"",""OptionsJson"":""[\""Option1\"",\""Option2\"",\""Option3\"",\""Option4\""]"",""CorrectAnswer"":""string""}}]";

            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API error: {response.StatusCode}");

            var responseString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseString);
            var rawText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content")
                .GetProperty("parts")[0].GetProperty("text").GetString()?.Trim() ?? "";

            if (rawText.StartsWith("```"))
                rawText = rawText.Replace("```json", "").Replace("```", "").Trim();

            return JsonSerializer.Deserialize<List<GeminiQuestionDto>>(rawText) ?? new List<GeminiQuestionDto>();
        }

        private async Task<List<GeminiQuestionDto>> GenerateAiQuestionsBatch(List<(int phaseNumber, List<string> topics)> phases, int categoryId)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";
            var phasesBlock = string.Join("\n", phases.Select(p =>
                $"Phase {p.phaseNumber} topics: [{string.Join(", ", p.topics)}]"));

            string prompt = $@"Generate exactly 10 multiple-choice questions for EACH phase below.
All questions must be returned as a SINGLE JSON array.
Each object MUST include a ""PhaseNumber"" field indicating which phase it belongs to.
Category ID: {categoryId}.

{phasesBlock}

Return ONLY raw JSON array.
Structure:
[{{""PhaseNumber"": 1, ""QuestionText"":""string"",""OptionsJson"":""[\""Option1\"",\""Option2\"",\""Option3\"",\""Option4\""]"",""CorrectAnswer"":""string""}}]";

            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API error: {response.StatusCode}");

            var responseString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseString);
            var rawText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content")
                .GetProperty("parts")[0].GetProperty("text").GetString()?.Trim() ?? "";

            if (rawText.StartsWith("```"))
                rawText = rawText.Replace("```json", "").Replace("```", "").Trim();

            return JsonSerializer.Deserialize<List<GeminiQuestionDto>>(rawText) ?? new List<GeminiQuestionDto>();
        }

        public async Task<GeneralResult> GenerateAllPhaseExamsAsync(int roadmapId, string studentId, int categoryId, List<(int phaseNumber, List<string> topics)> phases)
        {
            try
            {
                var allQuestions = await GenerateAiQuestionsBatch(phases, categoryId);
                if (allQuestions.Count == 0)
                    return GeneralResult.FailResult("Failed to parse exam questions from AI response.");

                var grouped = allQuestions.GroupBy(q => q.PhaseNumber);
                var now = DateTime.UtcNow;

                foreach (var group in grouped)
                {
                    var phaseNumber = group.Key;
                    var phaseTopics = phases.Where(p => p.phaseNumber == phaseNumber).SelectMany(p => p.topics).Distinct().ToList();

                    var batchId = Guid.NewGuid();
                    foreach (var q in group)
                    {
                        _unitOfWork.GeneratedExamQuestionRepository.Create(new GeneratedExamQuestion
                        {
                            StudentId = studentId,
                            BatchId = batchId,
                            CategoryId = categoryId,
                            Topic = phaseTopics.FirstOrDefault() ?? "General",
                            QuestionText = q.QuestionText,
                            OptionsJson = q.OptionsJson,
                            CorrectAnswer = q.CorrectAnswer,
                            CreatedAt = now
                        });
                    }

                    _unitOfWork.RoadmapPhaseExamRepository.Create(new RoadmapPhaseExam
                    {
                        RoadmapId = roadmapId,
                        PhaseNumber = phaseNumber,
                        ExamType = "Topic",
                        BatchId = batchId,
                        TopicKeywordsJson = JsonSerializer.Serialize(phaseTopics),
                        CreatedAt = now
                    });
                }

                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.SuccessResult("All phase exams generated successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error generating phase exams: {ex.Message}");
            }
        }
    }
}
