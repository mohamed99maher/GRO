using Microsoft.EntityFrameworkCore;
namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ExamQuestionResultRepository : GenericRepo<ExamQuestionResult>, IExamQuestionResultRepository
    {
        public ExamQuestionResultRepository(AppDbContext context) : base(context)
        {
        }
        // In the Repo
        public async Task<List<ExamQuestionResult>> GetQuestionResultsByHistoryId(int historyId)
        {
            return await _context.ExamQuestionResults
                .Where(r => r.HistoryId == historyId)
                .ToListAsync();
        }
    }
}
