using Amazon.BedrockRuntime;
using Amazon.BedrockRuntime.Model;
using Hangfire;
using Microsoft.Extensions.Options;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AIEngineService : IAIEngineService
    {
        private readonly HttpClient _httpClient;
        private readonly string _geminiApiKey;
        private readonly string _geminiModelName;
        private readonly IUnitOfWork _unitOfWork;


        public AIEngineService(HttpClient httpClient, IOptions<GeminiSettings> geminiSettings, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _geminiApiKey = geminiSettings.Value.ApiKey;
            _geminiModelName = geminiSettings.Value.ModelName;
            _unitOfWork = unitOfWork;

        }

        public async Task<GeneralResult> BackgroundGenerateAndSaveExamAsync(string studentId, int categoryId, List<string> preferredTopics)
        {
            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";

                string topicsString = string.Join(", ", preferredTopics);
                string prompt = $@"Generate 10 multiple-choice questions for topics: [{topicsString}]. Category ID: {categoryId}. 
                                 Return ONLY raw JSON array. Structure: 
                                 [{{""QuestionText"":""string"",""OptionsJson"":""[\""A\""]"",""CorrectAnswer"":""string""}}]";

                var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
                var jsonPayload = JsonSerializer.Serialize(requestBody);

                var content = new StringContent(jsonPayload, System.Text.Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(url, content);

                if (!response.IsSuccessStatusCode)
                    return GeneralResult.FailResult($"Gemini API error: {response.StatusCode}");

                var responseString = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(responseString);
                var rawTextResult = doc.RootElement.GetProperty("candidates")[0].GetProperty("content")
                                       .GetProperty("parts")[0].GetProperty("text").GetString()?.Trim() ?? "";

                if (rawTextResult.StartsWith("```"))
                    rawTextResult = rawTextResult.Replace("```json", "").Replace("```", "").Trim();

                var generatedQuestions = JsonSerializer.Deserialize<List<GeminiQuestionDto>>(rawTextResult);

                if (generatedQuestions == null || !generatedQuestions.Any())
                    return GeneralResult.FailResult("Failed to parse questions from AI.");

                var batchId = Guid.NewGuid();

                foreach (var q in generatedQuestions)
                {
                    _unitOfWork.GeneratedExamQuestionRepository.Create(new GeneratedExamQuestion
                    {
                        StudentId = studentId,
                        BatchId = batchId,
                        Topic = "Software Engineering",
                        CategoryId = categoryId,
                        QuestionText = q.QuestionText,
                        OptionsJson = q.OptionsJson,
                        CorrectAnswer = q.CorrectAnswer,
                        CreatedAt = DateTime.UtcNow
                    });
                }
                await _unitOfWork.SaveChangesAsync();
                return GeneralResult.SuccessResult("Exam generated and saved successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"System Error: {ex.Message}");
            }
        }

        public async Task<GeneralResult> TriggerBackgroundExamGenerationAsync(string studentId, int categoryId, List<string> preferredTopics)
        {
            try
            {
                var existingInterestsCount = await _unitOfWork.UserInterestRepository.CountUserInterestsAsync(studentId);
                var existingInterest = await _unitOfWork.UserInterestRepository.GetUserInterestByStudetIdAndCategoryId(studentId, categoryId);

                if (existingInterest != null)
                {
                    var oldTopics = JsonSerializer.Deserialize<List<string>>(existingInterest.PreferredTopicsJson) ?? new List<string>();
                    existingInterest.PreferredTopicsJson = JsonSerializer.Serialize(oldTopics.Union(preferredTopics).ToList());
                    existingInterest.ChosenAt = DateTime.UtcNow;
                    _unitOfWork.UserInterestRepository.Update(existingInterest);
                }
                else
                {
                    _unitOfWork.UserInterestRepository.Create(new UserInterest
                    {
                        StudentId = studentId,
                        CategoryId = categoryId,
                        PreferredTopicsJson = JsonSerializer.Serialize(preferredTopics),
                        ChosenAt = DateTime.UtcNow,
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await _unitOfWork.SaveChangesAsync();
                BackgroundJob.Enqueue<IAIEngineService>(Service => Service.BackgroundGenerateAndSaveExamAsync(studentId, categoryId, preferredTopics));

                return GeneralResult.SuccessResult("Background job queued successfully.");
            }
            catch (Exception ex)
            {
                return GeneralResult.FailResult($"Error triggering generation: {ex.Message}");
            }
        }

        public async Task<GeneralResult<List<DiagnosticExamQuestionDto>>> GetSavedDiagnosticExamAsync(string studentId)
        {
            try
            {
                var questions = await _unitOfWork.GeneratedExamQuestionRepository.GetLatestQuestionsByStudentIdAsync(studentId);

                if (questions == null || !questions.Any())
                    return GeneralResult<List<DiagnosticExamQuestionDto>>.NotFoundResult("No Questions Added.");

                var result = questions.Select(q => new DiagnosticExamQuestionDto
                {
                    Id = q.Id,
                    Topic = q.Topic,
                    BatchId = q.BatchId,
                    QuestionText = q.QuestionText,
                    Options = JsonSerializer.Deserialize<List<string>>(q.OptionsJson) ?? new List<string>()
                }).ToList();

                return GeneralResult<List<DiagnosticExamQuestionDto>>.SuccessResult(result);
            }
            catch (Exception ex)
            {
                return GeneralResult<List<DiagnosticExamQuestionDto>>.FailResult($"Error retrieving exams: {ex.Message}");
            }
        }

        public async Task<string> GeneratePerformanceReportAsync(List<QuestionResultDto> results)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";

            var requestBody = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = $@"Analyze this exam performance: {JsonSerializer.Serialize(results)}. 
                              Generate a report with Summary, Strengths, Weaknesses, and Advice.
                              Return ONLY JSON structure: {{""Summary"":""string"", ""Strengths"":[""string""], ""Weaknesses"":[""string""], ""PersonalizedAdvice"":""string""}}" } } }
                }
            };

            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new HttpRequestException($"Gemini API error: {response.StatusCode}");

            var responseJson = await response.Content.ReadAsStringAsync();

            var jsonDoc = JsonDocument.Parse(responseJson);
            var text = jsonDoc.RootElement
                              .GetProperty("candidates")[0]
                              .GetProperty("content")
                              .GetProperty("parts")[0]
                              .GetProperty("text")
                              .GetString();

            return text?.Replace("```json", "").Replace("```", "").Trim();
        }
    }
}