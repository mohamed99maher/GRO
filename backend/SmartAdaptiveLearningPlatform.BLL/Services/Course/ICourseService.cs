using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface ICourseService
    {
       
        Task<GeneralResult<CourseDetailDto>> GetCourseByIdAsync(int courseId, string? userId = null, bool isAdmin = false);
        Task<GeneralResult<PagedResult<CourseResponseDto>>> GetPagedCoursesAsync(CourseFilterParameters parameters);
        Task<GeneralResult<bool>> CreateCourseAsync(CreateCourseDto dto, string instructorId);
        Task<GeneralResult<bool>> UpdateCourseAsync(int courseId, UpdateCourseDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> DeleteCourseAsync(int courseId, string userId, bool isAdmin);
        Task<GeneralResult<bool>> AddOrUpdateRatingAsync(string studentId, CourseRatingRequestDto ratingDto);
        Task<GeneralResult<CourseRatingDistributionDto>> GetCourseRatingDistributionAsync(int courseId);
        Task<GeneralResult<CourseRatingsResultDto>> GetCourseRatingsAsync(int courseId, PaginationParameters parameters);
        Task<GeneralResult<bool>> UpdateRatingAsync(int ratingId, UpdateCourseRatingDto dto);
        Task<GeneralResult<bool>> AddTagsToCourseAsync(int courseId, AddTagsToCourseDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> RemoveTagFromCourseAsync(int courseId, int tagId, string userId, bool isAdmin);
        Task<GeneralResult<bool>> AddPrerequisitesAsync(int courseId, PrerequisiteListDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> UpdatePrerequisiteAsync(int prerequisiteId, PrerequisiteDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> RemovePrerequisiteAsync(int prerequisiteId, string userId, bool isAdmin);
        Task<GeneralResult<bool>> AddOutcomesAsync(int courseId, OutcomeListDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> UpdateOutcomeAsync(int outcomeId, OutcomeDto dto, string userId, bool isAdmin);
        Task<GeneralResult<bool>> RemoveOutcomeAsync(int outcomeId, string userId, bool isAdmin);
        Task<GeneralResult<List<TagDto>>> GetAllTagsAsync();

        // draft course
        Task<GeneralResult<CreateDraftCourseResponseDto>> CreateDraftCourseAsync(CreateDraftCourseDto dto);

        // review workflow
        Task<GeneralResult<CourseReviewStatusDto>> SubmitForReviewAsync(int courseId, string userId, bool isAdmin);
        Task<GeneralResult<CourseReviewStatusDto>> GetCourseReviewStatusAsync(int courseId, string userId, bool isAdmin);
        Task<GeneralResult<PagedResult<PendingCourseReviewDto>>> GetPendingReviewCoursesAsync(PaginationParameters pagination);
        Task<GeneralResult<CourseReviewStatusDto>> ReviewCourseAsync(int courseId, CourseReviewDecisionDto decision);

        // instructor dashboard
        Task<GeneralResult<List<InstructorCourseListItemDto>>> GetInstructorCoursesAsync(string instructorId, string? statusFilter = null);

        // admin dashboard
        Task<GeneralResult<PagedResult<AdminCourseListItemDto>>> GetAdminCoursesAsync(AdminCourseFilterParams parameters);
        Task<GeneralResult<AdminCourseDetailDto>> GetAdminCourseDetailAsync(int courseId);
        Task<GeneralResult> UpdateCourseStatusAsync(int courseId, UpdateCourseStatusDto dto);
    //    Task<GeneralResult<List<InstructorCourseListItemDto>>> GetInstructorCoursesAsync(
    //string instructorId,
    //string? statusFilter = null);


        Task<GeneralResult<InstructorCourseEditDto>>
        GetInstructorCourseForEditAsync(
            int courseId,
            string instructorId);


        Task<GeneralResult<InstructorMyCoursesResponseDto>>
        GetMyCoursesAsync(string instructorId);
    }
}
