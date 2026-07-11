using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapPhaseExamRepository : GenericRepo<RoadmapPhaseExam>, IRoadmapPhaseExamRepository
    {
        public RoadmapPhaseExamRepository(AppDbContext context) : base(context) { }

        public async Task<RoadmapPhaseExam?> GetByRoadmapAndPhaseAsync(int roadmapId, int phaseNumber)
        {
            return await _context.Set<RoadmapPhaseExam>()
                .FirstOrDefaultAsync(e => e.RoadmapId == roadmapId && e.PhaseNumber == phaseNumber);
        }

        public async Task<List<RoadmapPhaseExam>> GetByRoadmapIdAsync(int roadmapId)
        {
            return await _context.Set<RoadmapPhaseExam>()
                .Where(e => e.RoadmapId == roadmapId)
                .ToListAsync();
        }

        public async Task<RoadmapPhaseExam?> GetByBatchIdAsync(Guid batchId)
        {
            return await _context.Set<RoadmapPhaseExam>()
                .FirstOrDefaultAsync(e => e.BatchId == batchId);
        }
    }
}
