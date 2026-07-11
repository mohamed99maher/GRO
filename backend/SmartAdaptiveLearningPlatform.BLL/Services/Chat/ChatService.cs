using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEmbeddingService _embeddingService;
        private readonly IPineconeService _pineconeService;
        private readonly HttpClient _httpClient;
        private readonly string _geminiApiKey;
        private readonly string _geminiModelName;

        public ChatService(IUnitOfWork unitOfWork, IEmbeddingService embeddingService,
            IPineconeService pineconeService, HttpClient httpClient, IOptions<GeminiSettings> geminiSettings)
        {
            _unitOfWork = unitOfWork;
            _embeddingService = embeddingService;
            _pineconeService = pineconeService;
            _httpClient = httpClient;
            _geminiApiKey = geminiSettings.Value.ApiKey;
            _geminiModelName = geminiSettings.Value.ModelName;
        }

        public async Task<GeneralResult<ChatResponseDto>> AskQuestionAsync(string studentId, ChatRequestDto request)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(request.CourseId);
            if (course == null)
                return GeneralResult<ChatResponseDto>.NotFoundResult("Course not found.");

            var lecture = await _unitOfWork.Lectures.GetByIdAsync(request.LectureId);
            if (lecture == null)
                return GeneralResult<ChatResponseDto>.NotFoundResult("Lecture not found.");

            var module = await _unitOfWork.Modules.GetByIdAsync(lecture.ModuleId);
            if (module == null || module.CourseId != request.CourseId)
                return GeneralResult<ChatResponseDto>.FailResult("Lecture does not belong to the specified course.");

            float[] questionEmbedding;
            try
            {
                questionEmbedding = await _embeddingService.GenerateEmbeddingAsync(request.Question);
            }
            catch (Exception ex)
            {
                return GeneralResult<ChatResponseDto>.FailResult($"Failed to generate embedding: {ex.Message}");
            }

            List<(string Text, float Score)> relevantChunks;
            try
            {
                relevantChunks = await _pineconeService.QueryCourseAsync(request.CourseId, questionEmbedding, topK: 5);
            }
            catch (Exception ex)
            {
                return GeneralResult<ChatResponseDto>.FailResult($"Failed to search course material: {ex.Message}");
            }

            string context;
            if (relevantChunks.Count == 0)
            {
                context = "No relevant course material found for this question.";
            }
            else
            {
                context = string.Join("\n\n---\n\n", relevantChunks.Select(c => c.Text));
            }

            string answer;
            try
            {
                answer = await GenerateAnswerAsync(request.Question, context);
            }
            catch (Exception ex)
            {
                return GeneralResult<ChatResponseDto>.FailResult($"Failed to generate answer: {ex.Message}");
            }

            var chatMessage = new ChatMessage
            {
                StudentId = studentId,
                CourseId = request.CourseId,
                LectureId = request.LectureId,
                Question = request.Question,
                Answer = answer,
                CreatedAt = DateTime.UtcNow
            };

            _unitOfWork.ChatMessages.Create(chatMessage);
            await _unitOfWork.SaveChangesAsync();

            var response = new ChatResponseDto
            {
                Id = chatMessage.Id,
                CourseId = request.CourseId,
                LectureId = request.LectureId,
                Question = request.Question,
                Answer = answer,
                CreatedAt = chatMessage.CreatedAt
            };

            return GeneralResult<ChatResponseDto>.SuccessResult(response, "Answer generated successfully.");
        }

        public async Task<GeneralResult<List<ChatHistoryDto>>> GetChatHistoryAsync(string studentId, int courseId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<List<ChatHistoryDto>>.NotFoundResult("Course not found.");

            var messages = await _unitOfWork.ChatMessages
                .GetAllGenericAsync(m => m.StudentId == studentId && m.CourseId == courseId);

            var messageList = messages.OrderByDescending(m => m.CreatedAt).ToList();

            var lectureIds = messageList.Select(m => m.LectureId).Distinct().ToList();
            var lectures = await _unitOfWork.Lectures
                .GetAllGenericAsync(l => lectureIds.Contains(l.Id));
            var lectureDict = lectures.ToDictionary(l => l.Id, l => l.Title);

            var groupedByLecture = messageList
                .GroupBy(m => m.LectureId)
                .Select(g => new LectureChatGroupDto
                {
                    LectureId = g.Key,
                    LectureTitle = lectureDict.GetValueOrDefault(g.Key, "Unknown"),
                    Messages = g.Select(m => new ChatMessageDto
                    {
                        Id = m.Id,
                        Question = m.Question,
                        Answer = m.Answer,
                        CreatedAt = m.CreatedAt
                    }).ToList()
                }).ToList();

            var result = new List<ChatHistoryDto>
            {
                new ChatHistoryDto
                {
                    CourseId = courseId,
                    CourseTitle = course.Title,
                    Lectures = groupedByLecture
                }
            };

            return GeneralResult<List<ChatHistoryDto>>.SuccessResult(result);
        }

        private async Task<string> GenerateAnswerAsync(string question, string context)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/{_geminiModelName}:generateContent?key={_geminiApiKey}";

            string prompt = $@"You are a course assistant. Answer the student's question based on the course material below.

Course Material:
---
{context}
---

Student Question: {question}

Provide a clear, concise answer based on the material. If the material doesn't contain enough information to answer, say so honestly.";

            var requestBody = new { contents = new[] { new { parts = new[] { new { text = prompt } } } } };
            var jsonPayload = JsonSerializer.Serialize(requestBody);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
                throw new Exception($"Gemini API error: {response.StatusCode}");

            var responseString = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(responseString);
            var rawText = doc.RootElement.GetProperty("candidates")[0].GetProperty("content")
                               .GetProperty("parts")[0].GetProperty("text").GetString()?.Trim() ?? "";

            if (rawText.StartsWith("```"))
                rawText = rawText.Replace("```json", "").Replace("```", "").Trim();

            return rawText;
        }
    }
}
