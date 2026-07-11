using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapCertificateRepository : GenericRepo<RoadmapCertificate>, IRoadmapCertificateRepository
    {
        public RoadmapCertificateRepository(AppDbContext context) : base(context) { }

        public async Task<RoadmapCertificate?> GetByStudentAndRoadmapAsync(string studentId, int roadmapId)
        {
            return await _context.Set<RoadmapCertificate>()
                .Include(rc => rc.Student)
                .Include(rc => rc.Roadmap)
                .FirstOrDefaultAsync(rc => rc.StudentId == studentId && rc.RoadmapId == roadmapId);
        }

        public async Task<RoadmapCertificate?> GetByCodeAsync(string code)
        {
            return await _context.Set<RoadmapCertificate>()
                .Include(rc => rc.Student)
                .Include(rc => rc.Roadmap)
                .FirstOrDefaultAsync(rc => rc.CertificateCode == code);
        }
    }
}
