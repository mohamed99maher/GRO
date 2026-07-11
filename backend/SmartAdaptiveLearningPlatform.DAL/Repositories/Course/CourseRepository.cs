using Microsoft.EntityFrameworkCore;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseRepository : GenericRepo<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Course?> GetByIdWithDetailsAsync(int courseId)
        {
            return await _context.Set<Course>()
                .Include(c => c.Instructor)
                    .ThenInclude(i => i.InstructorProfile)
                .Include(c => c.Category)
                .Include(c => c.CourseTags)
                    .ThenInclude(ct => ct.Tag)
                .Include(c => c.Prerequisites)
                .Include(c => c.Outcomes)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.Lectures)
                        .ThenInclude(l => l.Questions)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == courseId);
        }

        public async Task<IEnumerable<Course>> SearchByCategoryAndKeywordsAsync(int categoryId, List<string> keywords)
        {
            return await _context.Set<Course>()
                .Include(c => c.Instructor)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.Lectures)
                .Where(c => c.CategoryId == categoryId && keywords.Any(k => c.Title.Contains(k)))
                .AsNoTracking()
                .ToListAsync();
        }


        public async Task<List<Course>> GetInstructorCoursesAsync(string instructorId)
        {
            return await _context.Courses
         .Where(c => c.InstructorId == instructorId)
         .Include(c => c.Instructor)
         .Include(c => c.Modules)
             .ThenInclude(m => m.Lectures)
         .Include(c => c.Enrollments)
         .Include(c => c.Ratings)
         .ToListAsync();
        }

        public async Task<Course?> GetInstructorCourseForEditAsync(
    int courseId,
    string instructorId)
        {
            return await _context.Courses
                .Where(c => c.Id == courseId &&
                            c.InstructorId == instructorId)
                .Include(c => c.CourseTags)
                    .ThenInclude(ct => ct.Tag)
                .Include(c => c.Prerequisites)
                .Include(c => c.Outcomes)
                .Include(c => c.Modules)
                    .ThenInclude(m => m.Lectures)
                .FirstOrDefaultAsync();
        }
    }
}
