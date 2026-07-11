namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IRoadmapRepository : IGenericRepo<StudentRoadmap>
    {
        Task<StudentRoadmap?> GetRoadmapWithLogsAsync(int roamapId);
        Task<StudentRoadmap?> GetByStudentAndCategoryAsync(string studentId, int categoryId);
        Task<StudentRoadmap?> GetLatestActiveByStudentAsync(string studentId);
        Task ArchiveStudentRoadmapsAsync(string studentId, int categoryId);
    }
}