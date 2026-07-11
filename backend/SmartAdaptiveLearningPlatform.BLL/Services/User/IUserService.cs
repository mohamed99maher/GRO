using Microsoft.AspNetCore.Http;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IUserService
    {
        Task<GeneralResult<UserProfileDto>> GetProfileAsync(string userId);

        Task<GeneralResult> UpdateProfileAsync(
            string userId,
            UserProfileDto dto);

        Task<GeneralResult> ChangePasswordAsync(
            string userId,
            ChangePasswordDto dto);

        Task<GeneralResult<string>> UpdateProfilePictureAsync(
            string userId,
            IFormFile file);
    }
}