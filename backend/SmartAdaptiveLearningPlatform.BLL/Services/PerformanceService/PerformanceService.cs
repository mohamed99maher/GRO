using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PerformanceService : IPerformanceService
    {

        private readonly IUnitOfWork _unitOfWork;

        public PerformanceService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<PerformanceReportDto>> GetReportByHistoryIdAsync(int historyId)
        {
            var reportModel = await _unitOfWork.ExamPerformanceReportRepository.GetByHistoryIdAsync(historyId);

            if (reportModel == null)
                return GeneralResult<PerformanceReportDto>.NotFoundResult("Report not found");

            // Magic: convert stored DB text to Object
            var details = JsonSerializer.Deserialize<PerformanceReportDto>(reportModel.ReportJson, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            var dto = new PerformanceReportDto
            {
                Summary = details?.Summary ?? "No summary available",
                Strengths = details?.Strengths ?? new List<string>(),
                Weaknesses = details?.Weaknesses ?? new List<string>(),
                PersonalizedAdvice = details?.PersonalizedAdvice ?? "No advice available"
            };

            return GeneralResult<PerformanceReportDto>.SuccessResult(dto);
        }
        public async Task<bool> IsPassedFinalExamAsync(string studentId, int courseId)
        {
            var studentReports = await _unitOfWork.ExamPerformanceReportRepository.GetAllAsync();
            var filteredReports = studentReports.Where(r => r.StudentId == studentId).ToList();
            if (filteredReports == null || !filteredReports.Any())
            {
                return false;
            }
            foreach (var report in filteredReports)
            {
                if (string.IsNullOrEmpty(report.ReportJson)) continue;

                var details = JsonSerializer.Deserialize<JsonElement>(report.ReportJson);

                // 🎯 Check if this report belongs to the requested course
                if (details.TryGetProperty("courseId", out var cIdProp) || details.TryGetProperty("CourseId", out cIdProp))
                {
                    if (cIdProp.GetInt32() == courseId)
                    {
                        if (details.TryGetProperty("score", out var scoreProperty) || details.TryGetProperty("Score", out scoreProperty))
                        {
                            return scoreProperty.GetInt32() >= 50;
                        }
                        if (details.TryGetProperty("isPassed", out var passedProperty) || details.TryGetProperty("IsPassed", out passedProperty))
                        {
                            return passedProperty.GetBoolean();
                        }
                        return true;
                    }
                }
            }
            return false;
        }

    }
}
