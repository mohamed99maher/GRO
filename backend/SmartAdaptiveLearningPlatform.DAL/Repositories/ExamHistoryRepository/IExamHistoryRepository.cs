namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IExamHistoryRepository:IGenericRepo<StudentExamHistory>
    {
        Task<List<StudentExamHistory>> GetStudentExamHistoryAsync(string studentId);
        Task<List<StudentExamHistory>> GetHistoryByStudentIdAsync(string studentId);
        Task<StudentExamHistory?> GetLastByStudentAndCategory(string studentId, int categoryId);
    }
}