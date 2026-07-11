namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface IRoadmapPhaseExamRepository : IGenericRepo<RoadmapPhaseExam>
    {
        Task<RoadmapPhaseExam?> GetByRoadmapAndPhaseAsync(int roadmapId, int phaseNumber);
        Task<List<RoadmapPhaseExam>> GetByRoadmapIdAsync(int roadmapId);
        Task<RoadmapPhaseExam?> GetByBatchIdAsync(Guid batchId);
    }
}
