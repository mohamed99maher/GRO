using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class StudentProgressService : IStudentProgressService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRoadmapExamService _roadmapExamService;

        public StudentProgressService(IUnitOfWork unitOfWork, IRoadmapExamService roadmapExamService)
        {
            _unitOfWork = unitOfWork;
            _roadmapExamService = roadmapExamService;
        }

        public async Task<GeneralResult<CourseProgressResponseDto>> GetCourseProgressAsync(string studentId, int courseId)
        {
            var course = await _unitOfWork.Courses.GetByIdAsync(courseId);
            if (course == null)
                return GeneralResult<CourseProgressResponseDto>.NotFoundResult("Course not found.");

            var allLectureIds = await _unitOfWork.Lectures
                .GetAllGenericAsync(l => l.Module.CourseId == courseId);
            var totalLessons = allLectureIds.Count();
            var lectureIds = allLectureIds.Select(l => l.Id).ToList();

            var completedLessons = await _unitOfWork.StudentLessonProgresses
                .GetAllGenericAsync(slp =>
                    slp.StudentId == studentId &&
                    lectureIds.Contains(slp.LessonId) &&
                    slp.IsCompleted);
            var completedCount = completedLessons.Count();

            var watchedLectureIds = new HashSet<int>(completedLessons.Select(slp => slp.LessonId));

            var lectures = allLectureIds
                .Select(l => new LectureProgressDto
                {
                    LectureId = l.Id,
                    Title = l.Title,
                    DisplayOrder = l.DisplayOrder,
                    IsWatched = watchedLectureIds.Contains(l.Id)
                })
                .OrderBy(l => l.DisplayOrder)
                .ToList();

            var percentage = totalLessons > 0
                ? Math.Round((decimal)completedCount / totalLessons * 100, 2)
                : 0m;

            var response = new CourseProgressResponseDto
            {
                CourseId = courseId,
                CourseTitle = course.Title,
                CurrentPercentage = percentage,
                CompletedLessons = completedCount,
                TotalLessons = totalLessons,
                Lectures = lectures
            };

            return GeneralResult<CourseProgressResponseDto>.SuccessResult(response);
        }

        public async Task<GeneralResult<LessonCompleteResponseDto>> CompleteLessonAsync(string studentId, LessonCompleteRequestDto dto)
        {
            var existing = await _unitOfWork.StudentLessonProgresses
                .FirstOrDefaultAsync(slp => slp.StudentId == studentId && slp.LessonId == dto.LessonId);

            if (existing == null)
            {
                _unitOfWork.StudentLessonProgresses.Create(new StudentLessonProgress
                {
                    StudentId = studentId,
                    LessonId = dto.LessonId,
                    IsCompleted = true,
                    CompletedAt = DateTime.UtcNow
                });
            }

            var allLectureIds = await _unitOfWork.Lectures
                .GetAllGenericAsync(l => l.Module.CourseId == dto.CourseId);
            var totalLessons = allLectureIds.Count();

            var lectureIds = allLectureIds.Select(l => l.Id).ToList();

            var completedLessons = await _unitOfWork.StudentLessonProgresses
                .GetAllGenericAsync(slp =>
                    slp.StudentId == studentId &&
                    lectureIds.Contains(slp.LessonId) &&
                    slp.IsCompleted);
            var completedCount = completedLessons.Count();

            var percentage = totalLessons > 0
                ? Math.Round((decimal)completedCount / totalLessons * 100, 2)
                : 0m;

            var courseProgress = await _unitOfWork.StudentCourseProgresses
                .FirstOrDefaultAsync(scp => scp.StudentId == studentId && scp.CourseId == dto.CourseId,
                    trackChanges: true);

            if (courseProgress != null)
            {
                courseProgress.CurrentPercentage = percentage;
                _unitOfWork.StudentCourseProgresses.Update(courseProgress);
            }
            else
            {
                _unitOfWork.StudentCourseProgresses.Create(new StudentCourseProgress
                {
                    StudentId = studentId,
                    CourseId = dto.CourseId,
                    CurrentPercentage = percentage
                });
            }

            await _unitOfWork.SaveChangesAsync();

            if (percentage >= 70)
            {
                await TriggerCourseExamIfNeeded(studentId, dto.CourseId);
            }

            var response = new LessonCompleteResponseDto
            {
                LessonId = dto.LessonId,
                IsCompleted = true,
                CurrentCoursePercentage = percentage
            };

            return GeneralResult<LessonCompleteResponseDto>.SuccessResult(response, "Lesson progress updated.");
        }

        private async Task TriggerCourseExamIfNeeded(string studentId, int courseId)
        {
            var existingExam = await _unitOfWork.RoadmapPhaseExamRepository
                .FirstOrDefaultAsync(e => e.CourseId == courseId && e.ExamType == "Course");
            if (existingExam != null)
                return;

            var roadmaps = await _unitOfWork.RoadmapRepository
                .GetAllGenericAsync(r => r.StudentId == studentId && !r.IsArchived);
            var activeRoadmap = roadmaps.FirstOrDefault();
            if (activeRoadmap == null)
                return;

            var steps = JsonSerializer.Deserialize<List<RoadmapStepDto>>(activeRoadmap.RoadmapStepsJson);
            var matchingStep = steps?.FirstOrDefault(s => s.RequiredCourseId == courseId);
            if (matchingStep == null)
                return;

            await _roadmapExamService.GenerateCourseExamAsync(
                activeRoadmap.Id, matchingStep.StepNumber, studentId, activeRoadmap.CategoryId, courseId);
        }
    }
}
