using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IInstructorDashboardService
    {
        Task<GeneralResult<InstructorDashboardOverviewDto>> GetOverviewAsync(string instructorId);

        Task<GeneralResult<List<CourseLeaderboardDto>>>
            GetCourseLeaderboardAsync(string instructorId, string? search = null);
    }
}
