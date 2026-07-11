using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapRepository : GenericRepo<StudentRoadmap>, IRoadmapRepository
    {
        public RoadmapRepository(AppDbContext context) : base(context) { }

        public async Task<StudentRoadmap?> GetRoadmapWithLogsAsync(int roamapId)
        {
            return await _context.Set<StudentRoadmap>()
                .Include(r => r.RoadmapActivityLogs)
                .FirstOrDefaultAsync(r => r.Id == roamapId);
        }

        public async Task<StudentRoadmap?> GetByStudentAndCategoryAsync(string studentId, int categoryId)
        {
            return await _context.Set<StudentRoadmap>()
                .FirstOrDefaultAsync(r => r.StudentId == studentId && r.CategoryId == categoryId);
        }

        public async Task<StudentRoadmap?> GetLatestActiveByStudentAsync(string studentId)
        {
            return await _context.Set<StudentRoadmap>()
                .Where(r => r.StudentId == studentId && !r.IsArchived)
                .OrderByDescending(r => r.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task ArchiveStudentRoadmapsAsync(string studentId, int categoryId)
        {
            var active = await _context.Set<StudentRoadmap>()
                .Where(r => r.StudentId == studentId && r.CategoryId == categoryId && !r.IsArchived)
                .ToListAsync();

            foreach (var roadmap in active)
            {
                roadmap.IsArchived = true;
            }
        }
    }
}
