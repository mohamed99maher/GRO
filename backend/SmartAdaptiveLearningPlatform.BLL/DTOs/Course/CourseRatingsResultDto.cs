using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseRatingsResultDto
    {
        public CourseRatingDistributionDto Distribution { get; set; } = new();
        public PagedResult<CourseRatingResponseDto> Ratings { get; set; } = new();
    }
}
