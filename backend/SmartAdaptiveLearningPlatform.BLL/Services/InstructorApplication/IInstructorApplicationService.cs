using SmartAdaptiveLearningPlatform.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IInstructorApplicationService
    {
        Task<GeneralResult<ApplicationReviewDto>> ApplyAsInstructorAsync(InstructorApplyDto dto);

        Task<GeneralResult<IEnumerable<InstructorApplicationResponseDto>>> GetPendingApplicationsAsync();

        Task<GeneralResult<InstructorApplicationResponseDto>> GetApplicationByIdAsync(int id);
        
        Task<GeneralResult> UpdateDecisionAsync(int applicationId, UpdateInstructorDecisionDto dto);

        Task<GeneralResult<IEnumerable<InstructorApplicationResponseDto>>> GetAllApplicationsAsync();

        Task<GeneralResult> GetApplicationStatusAsync(string userId);

        Task<GeneralResult<PagedResult<InstructorApplicationDashboardDto>>> GetDashboardApplicationsAsync(InstructorApplicationFilterParams parameters);

        //Task<GeneralResult> AcceptApplicationAsync(int applicationId);

        //Task<GeneralResult> RejectApplicationAsync(int id);
    }
}
