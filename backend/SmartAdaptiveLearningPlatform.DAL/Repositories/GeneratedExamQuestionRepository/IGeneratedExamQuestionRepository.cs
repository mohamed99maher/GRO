namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IGeneratedExamQuestionRepository:IGenericRepo<GeneratedExamQuestion>
    {
        Task<List<GeneratedExamQuestion>> GetQuestionsByStudentAndCategory(string studentId, int categoryId);
        Task<List<GeneratedExamQuestion>> GetQuestionsByStudentIdAsync(string studentId);
        Task<List<GeneratedExamQuestion>> GetLatestQuestionsByStudentIdAsync(string studentId);
        Task<List<GeneratedExamQuestion>> GetByBatchIdAsync(Guid batchId);
    }
}