using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IRoadmapService
    {
        Task<GeneralResult> GenerateAndSaveRoadmapAsync(string studentId, int categoryId, int historyId);
        Task<GeneralResult> UpdateRoadmapProgressAsync(string studentId, int roadmapId, int phaseNumber, string action, string? reason);
        Task<GeneralResult<RoadmapDisplayDto>> GetRoadmapForDisplayAsync(string studentId);
        Task<GeneralResult<RoadmapDisplayDto>> GetRoadmapByIdAsync(int roadmapId, string studentId);
        Task<GeneralResult<List<RoadmapListItemDto>>> GetStudentRoadmapsAsync(string studentId);
    }
}