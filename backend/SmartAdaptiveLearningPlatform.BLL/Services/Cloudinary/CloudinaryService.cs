using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Text.RegularExpressions;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CloudinaryService : ICloudinaryService
    {
        private readonly Cloudinary _cloudinary;
        private readonly CloudinarySettings _config;

        public CloudinaryService(IOptions<CloudinarySettings> config)
        {
            _config = config.Value;
            var account = new Account(
                _config.CloudName,
                _config.ApiKey,
                _config.ApiSecret
            );

            _cloudinary = new Cloudinary(account);
            _cloudinary.Api.Secure = true;
        }

        public async Task<string> UploadImageAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return string.Empty;

            using var stream = file.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"SmartPlatform/{folderName}"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl?.ToString() ?? string.Empty;
        }

        public async Task<string> UploadPdfAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return string.Empty;

            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"SmartPlatform/{folderName}",
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl?.ToString() ?? string.Empty;
        }

        public async Task<VideoUploadResultDto> UploadVideoAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0)
                return new VideoUploadResultDto();

            using var stream = file.OpenReadStream();
            var uploadParams = new VideoUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"SmartPlatform/{folderName}"
            };

            var uploadResult = await _cloudinary.UploadLargeAsync(uploadParams);
            return new VideoUploadResultDto
            {
                VideoUrl = uploadResult.SecureUrl?.ToString() ?? string.Empty,
                DurationInSeconds = uploadResult.Duration
            };
        }

        public async Task<string> UploadFileAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return string.Empty;

            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"SmartPlatform/{folderName}"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl?.ToString() ?? string.Empty;
        }

        public async Task<string> UploadAudioAsync(IFormFile file, string folderName)
        {
            if (file == null || file.Length == 0) return string.Empty;

            using var stream = file.OpenReadStream();
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(file.FileName, stream),
                Folder = $"SmartPlatform/{folderName}"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            return uploadResult.SecureUrl?.ToString() ?? string.Empty;
        }

        public async Task<bool> DeleteFileAsync(string publicId)
        {
            if (string.IsNullOrEmpty(publicId)) return false;

            var deleteParams = new DeletionParams(publicId);
            var result = await _cloudinary.DestroyAsync(deleteParams);
            return result.Result == "ok";
        }

        public async Task<string> GetAudioUrlFromVideoAsync(string videoUrl)
        {
            var publicId = await GetPublicIdFromUrl(videoUrl);
            if (string.IsNullOrEmpty(publicId)) return string.Empty;

            var audioUrl = $"https://res.cloudinary.com/{_config.CloudName}/video/upload/f_mp3/{publicId}.mp3";

            return audioUrl;
        }

        public async Task<string> GetSignedVideoUrlAsync(string videoUrl, int expirationMinutes = 60)
        {
            var publicId = await GetPublicIdFromUrl(videoUrl);
            if (string.IsNullOrEmpty(publicId))
                return string.Empty;

            var signedUrl = _cloudinary.Api.Url
                .ResourceType("video")
                .Type("upload")
                .Signed(true)
                .BuildUrl(publicId);

            return signedUrl;
        }

        public async Task<string> GetHlsVideoUrlAsync(string videoUrl)
        {
            var publicId = await GetPublicIdFromUrl(videoUrl);
            if (string.IsNullOrEmpty(publicId))
                return string.Empty;

            var hlsUrl = _cloudinary.Api.Url
                .ResourceType("video")
                .Type("upload")
                .Signed(true)
                .Transform(new Transformation().StreamingProfile("auto"))
                .Format("m3u8")
                .BuildUrl(publicId);

            return hlsUrl;
        }

        public Task<string> GetPublicIdFromUrl(string fileUrl)
        {
            if (string.IsNullOrEmpty(fileUrl)) return Task.FromResult(string.Empty);

            var match = Regex.Match(fileUrl, @$"/upload/(?:v\d+/)?(.+?)\.[a-zA-Z0-9]+$");
            if (match.Success)
            {
                return Task.FromResult(match.Groups[1].Value);
            }

            return Task.FromResult(string.Empty);
        }
    }
}
