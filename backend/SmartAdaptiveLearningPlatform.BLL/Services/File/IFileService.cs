using Microsoft.AspNetCore.Http;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IFileService
    {
        bool DeleteFile(string fileUrl);
        Task<string> UploadFileAsync(IFormFile file, string folderName, string[] allowedExtensions, long maxFileSizeInBytes = 25600);
        Task<VideoUploadResultDto> UploadVideoAsync(IFormFile file, string folderName, string[] allowedExtensions, long maxFileSizeInBytes = 25600);
        Task<string> ExtractAudioFromVideoAsync(string videoFullPath);

    }
}
