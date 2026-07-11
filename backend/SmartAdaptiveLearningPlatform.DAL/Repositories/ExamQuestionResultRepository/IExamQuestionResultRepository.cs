namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IExamQuestionResultRepository: IGenericRepo<ExamQuestionResult>
    {
        Task<List<ExamQuestionResult>> GetQuestionResultsByHistoryId(int historyId);
    }
}