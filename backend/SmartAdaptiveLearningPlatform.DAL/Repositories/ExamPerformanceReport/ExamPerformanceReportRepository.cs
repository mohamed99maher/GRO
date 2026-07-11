using Microsoft.EntityFrameworkCore;
namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ExamPerformanceReportRepository : GenericRepo<ExamPerformanceReport>, IExamPerformanceReportRepository
    {
        public ExamPerformanceReportRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<ExamPerformanceReport?> GetByHistoryIdAsync(int historyId)
        {
            return await _context.Set<ExamPerformanceReport>()
                .FirstOrDefaultAsync(r => r.HistoryId == historyId);
        }
    }
}
