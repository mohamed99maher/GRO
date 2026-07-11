using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public interface ICourseRepository : IGenericRepo<Course>
    {
        Task<IEnumerable<Course>> SearchByCategoryAndKeywordsAsync(int categoryId, List<string> keywords);
        Task<Course?> GetByIdWithDetailsAsync(int courseId);

        Task<List<Course>> GetInstructorCoursesAsync(string instructorId);

        Task<Course?> GetInstructorCourseForEditAsync(int courseId, string instructorId);
    }
}
