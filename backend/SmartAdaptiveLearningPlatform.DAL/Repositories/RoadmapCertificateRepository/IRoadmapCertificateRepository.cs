namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IRoadmapCertificateRepository : IGenericRepo<RoadmapCertificate>
    {
        Task<RoadmapCertificate?> GetByStudentAndRoadmapAsync(string studentId, int roadmapId);
        Task<RoadmapCertificate?> GetByCodeAsync(string code);
    }
}
