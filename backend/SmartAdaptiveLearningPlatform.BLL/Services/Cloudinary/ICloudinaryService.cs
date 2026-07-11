using Microsoft.AspNetCore.Http;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface ICloudinaryService
    {
        Task<string> UploadImageAsync(IFormFile file, string folderName);
        Task<VideoUploadResultDto> UploadVideoAsync(IFormFile file, string folderName);
        Task<string> UploadPdfAsync(IFormFile file, string folderName);
        Task<string> UploadFileAsync(IFormFile file, string folderName);
        Task<bool> DeleteFileAsync(string publicId);
        Task<string> UploadAudioAsync(IFormFile file, string folderName);
        Task<string> GetPublicIdFromUrl(string fileUrl);
        Task<string> GetAudioUrlFromVideoAsync(string videoUrl);
        Task<string> GetSignedVideoUrlAsync(string videoUrl, int expirationMinutes = 60);
        Task<string> GetHlsVideoUrlAsync(string videoUrl);
    }
}
