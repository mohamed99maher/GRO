using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IActivityService
    {
        Task<GeneralResult<PagedResult<ActivityDto>>> GetActivitiesAsync(string? type = null, int pageNumber = 1, int pageSize = 10);
    }
}
