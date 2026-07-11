using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface ICertificateService
    {
        Task<GeneralResult<CertificateResponseDto>> GenerateCertificateAsync(string studentId, int courseId);
        Task<GeneralResult<CertificateResponseDto>> DownloadCertificateByCodeAsync(string code, string studentId);

    }
}
