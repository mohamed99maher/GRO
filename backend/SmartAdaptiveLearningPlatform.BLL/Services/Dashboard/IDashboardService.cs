using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IDashboardService
    {
        Task<GeneralResult<DashboardStatsDto>> GetStatsAsync();
    }
}
