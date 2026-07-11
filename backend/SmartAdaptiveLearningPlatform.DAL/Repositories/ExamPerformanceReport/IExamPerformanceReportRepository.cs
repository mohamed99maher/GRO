namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IExamPerformanceReportRepository:IGenericRepo<ExamPerformanceReport>
    {
        Task<ExamPerformanceReport?> GetByHistoryIdAsync(int historyId);
    }
}