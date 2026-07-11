using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IAiSourceService
    {
        Task<GeneralResult<PagedResult<AiSourceDto>>> GetAllAsync(AiSourceFilterParams parameters);
        Task<GeneralResult<AiSourceDto>> UpdateAsync(int id, UpdateAiSourceDto dto);
    }
}
