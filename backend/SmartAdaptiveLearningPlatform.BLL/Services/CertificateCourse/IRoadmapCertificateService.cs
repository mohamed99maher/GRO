using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IRoadmapCertificateService
    {
        Task<GeneralResult<RoadmapCertificateResponseDto>> GenerateRoadmapCertificateAsync(string studentId, int roadmapId);
        Task<GeneralResult<RoadmapCertificateResponseDto>> GetRoadmapCertificateAsync(string code);
    }
}
