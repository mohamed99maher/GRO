using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IExamService
    {
        Task<GeneralResult<ExamResultDto>> SubmitExamAsync(ExamSubmissionDto submission, string studentId);
        Task<GeneralResult<List<ExamHistoryDto>>> GetStudentExamHistoryAsync(string studentId);
        Task ProcessPerformanceReportJob(string studentId, int categoryId, int historyId, List<QuestionResultDto> results);
    }
}