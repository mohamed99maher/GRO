using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ExamHistoryRepository : GenericRepo<StudentExamHistory>, IExamHistoryRepository
    {
        public ExamHistoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<StudentExamHistory>> GetStudentExamHistoryAsync(string studentId)
        {
            return await _context.Set<StudentExamHistory>()
                .Where(h => h.StudentId == studentId)
                .OrderByDescending(h => h.TakenAt) // Show latest exams first
                .ToListAsync();
        }

        public async Task<List<StudentExamHistory>> GetHistoryByStudentIdAsync(string studentId)
        {
            return await _context.StudentExamHistories
                .Where(h => h.StudentId == studentId)
                .OrderByDescending(h => h.TakenAt) // Show latest exams first
                .ToListAsync();
        }

        public async Task<StudentExamHistory?> GetLastByStudentAndCategory(string studentId, int categoryId)
        {
            return await _context.Set<StudentExamHistory>()
                .AsNoTracking()
                .Where(h => h.StudentId == studentId && h.CategoryId == categoryId)
                .OrderByDescending(h => h.TakenAt) // Get the latest one
                .FirstOrDefaultAsync();
        }
    }
}
