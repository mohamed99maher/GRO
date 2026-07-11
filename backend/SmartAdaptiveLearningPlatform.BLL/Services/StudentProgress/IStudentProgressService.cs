using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IStudentProgressService
    {
        Task<GeneralResult<LessonCompleteResponseDto>> CompleteLessonAsync(string studentId, LessonCompleteRequestDto dto);
        Task<GeneralResult<CourseProgressResponseDto>> GetCourseProgressAsync(string studentId, int courseId);
    }
}
