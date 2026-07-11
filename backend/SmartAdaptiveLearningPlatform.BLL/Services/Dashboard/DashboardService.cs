using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.DAL;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class DashboardService : IDashboardService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(UserManager<ApplicationUser> userManager, IUnitOfWork unitOfWork)
        {
            _userManager = userManager;
            _unitOfWork = unitOfWork;
        }

        public async Task<GeneralResult<DashboardStatsDto>> GetStatsAsync()
        {
            var totalUsers = await _userManager.Users.CountAsync();
            var students = (await _userManager.GetUsersInRoleAsync(Roles.Student)).Count;
            var instructors = (await _userManager.GetUsersInRoleAsync(Roles.Instructor)).Count;

            var allCourses = await _unitOfWork.Courses.GetAllGenericAsync(trackChanges: false);
            var courseList = allCourses.ToList();
            var published = courseList.Count(c => c.ReviewStatus == CourseReviewStatus.Approved);
            var pendingCourses = courseList.Count(c => c.ReviewStatus == CourseReviewStatus.Pending);

            var instructorApps = await _unitOfWork.InstructorApplicationRepo
                .GetAllGenericAsync(trackChanges: false);
            var instructorAppsCount = instructorApps.Count();

            var stats = new DashboardStatsDto
            {
                TotalUsers = totalUsers,
                TotalStudents = students,
                TotalInstructors = instructors,
                PublishedCourses = published,
                PendingCourses = pendingCourses,
                InstructorApplications = instructorAppsCount,
                Trends = new DashboardTrendDto()
            };

            return GeneralResult<DashboardStatsDto>.SuccessResult(stats);
        }
    }
}
