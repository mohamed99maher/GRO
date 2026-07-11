using Microsoft.AspNetCore.Http;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class FileService : IFileService
    {
        private readonly ICloudinaryService _cloudinaryService;

        public FileService(ICloudinaryService cloudinaryService)
        {
            _cloudinaryService = cloudinaryService;
        }

        public async Task<string> UploadFileAsync(
            IFormFile file,
            string folderName,
            string[] allowedExtensions,
            long maxFileSizeInBytes = 25 * 1024)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file was uploaded.");

            if (file.Length > maxFileSizeInBytes)
            {
                var maxSizeInMb = maxFileSizeInBytes / 1024;
                throw new InvalidOperationException($"File size exceeds the maximum allowed limit of {maxSizeInMb} KB.");
            }

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException($"Invalid file type. Allowed types are: {string.Join(", ", allowedExtensions)}");

            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp", ".bmp" };
            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".flv", ".mkv" };
            var pdfExtensions = new[] { ".pdf" };
            var audioExtensions = new[] { ".mp3", ".wav", ".flac", ".m4a" };

            string url;
            if (imageExtensions.Contains(extension))
            {
                url = await _cloudinaryService.UploadImageAsync(file, folderName);
            }
            else if (videoExtensions.Contains(extension))
            {
                var videoResult = await _cloudinaryService.UploadVideoAsync(file, folderName);
                url = videoResult.VideoUrl;
            }
            else if (pdfExtensions.Contains(extension))
            {
                url = await _cloudinaryService.UploadPdfAsync(file, folderName);
            }
            else if (audioExtensions.Contains(extension))
            {
                url = await _cloudinaryService.UploadAudioAsync(file, folderName);
            }
            else
            {
                url = await _cloudinaryService.UploadFileAsync(file, folderName);
            }

            if (string.IsNullOrEmpty(url))
                throw new InvalidOperationException("Failed to upload file to Cloudinary.");

            return url;
        }

        public async Task<VideoUploadResultDto> UploadVideoAsync(
            IFormFile file,
            string folderName,
            string[] allowedExtensions,
            long maxFileSizeInBytes = 25 * 1024)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file was uploaded.");

            if (file.Length > maxFileSizeInBytes)
            {
                var maxSizeInMb = maxFileSizeInBytes / 1024;
                throw new InvalidOperationException($"File size exceeds the maximum allowed limit of {maxSizeInMb} KB.");
            }

            var extension = Path.GetExtension(file.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new InvalidOperationException($"Invalid file type. Allowed types are: {string.Join(", ", allowedExtensions)}");

            var result = await _cloudinaryService.UploadVideoAsync(file, folderName);

            if (string.IsNullOrEmpty(result.VideoUrl))
                throw new InvalidOperationException("Failed to upload file to Cloudinary.");

            return result;
        }

        public bool DeleteFile(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return false;

            if (fileUrl.Contains("res.cloudinary.com"))
            {
                var publicId = _cloudinaryService.GetPublicIdFromUrl(fileUrl).Result;
                if (string.IsNullOrEmpty(publicId)) return false;

                return _cloudinaryService.DeleteFileAsync(publicId).Result;
            }

            try
            {
                if (System.IO.File.Exists(fileUrl))
                {
                    System.IO.File.Delete(fileUrl);
                    return true;
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        public async Task<string> ExtractAudioFromVideoAsync(string videoPath)
        {
            var audioUrl = await _cloudinaryService.GetAudioUrlFromVideoAsync(videoPath);
            if (string.IsNullOrEmpty(audioUrl))
                throw new InvalidOperationException("Failed to generate audio URL from Cloudinary video.");

            string audioTempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.mp3");

            using var httpClient = new HttpClient();
            using var response = await httpClient.GetAsync(audioUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();

            await using var fileStream = new FileStream(audioTempPath, FileMode.Create, FileAccess.Write, FileShare.None);
            await response.Content.CopyToAsync(fileStream);

            return audioTempPath;
        }
    }
}