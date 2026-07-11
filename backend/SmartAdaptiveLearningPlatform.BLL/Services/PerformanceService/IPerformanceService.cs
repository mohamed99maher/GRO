using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IPerformanceService
    {
        Task<GeneralResult<PerformanceReportDto>> GetReportByHistoryIdAsync(int historyId);
        Task<bool> IsPassedFinalExamAsync(string studentId, int courseId);
    }
}