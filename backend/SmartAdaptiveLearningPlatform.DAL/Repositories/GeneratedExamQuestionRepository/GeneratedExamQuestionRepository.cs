using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class GeneratedExamQuestionRepository : GenericRepo<GeneratedExamQuestion>, IGeneratedExamQuestionRepository
    {
        public GeneratedExamQuestionRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<List<GeneratedExamQuestion>> GetQuestionsByStudentIdAsync(string studentId)
        {
            return await _context.Set<GeneratedExamQuestion>()
                .Where(q => q.StudentId == studentId)
                .ToListAsync();
        }
        public async Task<List<GeneratedExamQuestion>> GetQuestionsByStudentAndCategory(string studentId, int categoryId)
        {
            return await _context.GeneratedExamQuestions
                .Where(q => q.StudentId == studentId && q.CategoryId == categoryId)
                .OrderByDescending(q => q.CreatedAt) // Get the student's most recent exam
                .ToListAsync();
        }

        public async Task<List<GeneratedExamQuestion>> GetLatestQuestionsByStudentIdAsync(string studentId)
        {
            // Get the latest date questions were generated for this student that are not completed
            var latestDate = await _context.GeneratedExamQuestions
                .Where(q => q.StudentId == studentId && !q.IsCompleted)
                .MaxAsync(q => (DateTime?)q.CreatedAt) ?? DateTime.MinValue;

            // Return only questions generated at that moment
            return await _context.GeneratedExamQuestions
                .Where(q => q.StudentId == studentId && q.CreatedAt == latestDate && !q.IsCompleted)
                .ToListAsync();
        }

        public async Task<List<GeneratedExamQuestion>> GetByBatchIdAsync(Guid batchId)
        {
            // Return only questions with this BatchId
            return await _context.GeneratedExamQuestions
                .Where(q => q.BatchId == batchId)
                .ToListAsync();
        }
    }
}
