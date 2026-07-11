using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorDashboardService : IInstructorDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public InstructorDashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<GeneralResult<InstructorDashboardOverviewDto>> GetOverviewAsync(string instructorId)
        {
            var courses = await _unitOfWork.Courses
                .GetInstructorCoursesAsync(instructorId);


            if (!courses.Any())
            {
                return GeneralResult<InstructorDashboardOverviewDto>
                    .FailResult("No courses found");
            }


            var wallet = await _unitOfWork.InstructorWalletRepo
                .GetByInstructorIdAsync(instructorId);


            var firstCourse = courses.First();


            var dto = new InstructorDashboardOverviewDto
            {
                FirstName = firstCourse.Instructor.FirstName,

                TotalCourses = courses.Count,

                AverageRating = courses.Any()
                    ? Math.Round(courses.Average(c => c.AverageRating), 2)
                    : 0,

                TotalStudents = courses
                    .SelectMany(c => c.Enrollments)
                    .Count(e => e.PaymentStatus == "Paid"),

                TotalEarnings = wallet?.TotalEarnings ?? 0
            };


            return GeneralResult<InstructorDashboardOverviewDto>
                .SuccessResult(dto);
        }

        public async Task<GeneralResult<List<CourseLeaderboardDto>>> GetCourseLeaderboardAsync(
           string instructorId,
           string? search = null)
        {

            var courses = await _unitOfWork.Courses
                .GetInstructorCoursesAsync(instructorId);


            if (!string.IsNullOrWhiteSpace(search))
            {
                courses = courses
                    .Where(c => c.Title.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var leaderboard = courses
                .Select(c => new CourseLeaderboardDto
                {
                    CourseName = c.Title,

                    Students = c.Enrollments
                        .Count(e => e.PaymentStatus == "Paid"),

                    Rating = c.AverageRating,

                    Earnings =
                        c.Price *
                        c.Enrollments.Count(e =>
                            e.PaymentStatus == "Paid")
                })
                .OrderByDescending(c => c.Earnings)
                .Select((c, index) => new CourseLeaderboardDto
                {
                    Rank = index + 1,
                    CourseName = c.CourseName,
                    Students = c.Students,
                    Rating = c.Rating,
                    Earnings = c.Earnings
                })
                .ToList();

            return GeneralResult<List<CourseLeaderboardDto>>
                .SuccessResult(leaderboard);
        }
    }
}

