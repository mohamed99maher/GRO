using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class UserInterestRepository : GenericRepo<UserInterest>, IUserInterestRepository
    {
        public UserInterestRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<UserInterest?> GetUserInterestByStudetIdAndCategoryId (string studetId, int categoryId)
        {
            return await _context.Set<UserInterest>()
                .FirstOrDefaultAsync(ui => ui.StudentId == studetId && ui.CategoryId == categoryId);
        }

        public async Task<int> CountUserInterestsAsync(string studentId)
        {
            return await _context.UserInterests
                .CountAsync(u => u.StudentId == studentId);
        }

        public async Task ReplaceAllForStudentAsync(string userId, List<(int CategoryId, string PreferredTopics)> interests)
        {
            await _context.UserInterests
                .Where(ui => ui.StudentId == userId)
                .ExecuteDeleteAsync();

            await _context.UserInterests.AddRangeAsync(
                interests.Select(i => new UserInterest
                {
                    StudentId = userId,
                    CategoryId = i.CategoryId,
                    PreferredTopicsJson = i.PreferredTopics,
                    ChosenAt = DateTime.UtcNow
                })
            );
        }
    }
}
