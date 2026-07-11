using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SmartAdaptiveLearningPlatform.Common;
using SmartAdaptiveLearningPlatform.BLL;

namespace SmartAdaptiveLearningPlatform.API
{
    [ApiController]
    [Authorize]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("profile")]
        public async Task<ActionResult<GeneralResult<UserProfileDto>>>
            GetProfile()
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var result =
                await _userService.GetProfileAsync(
                    userId!);

            if (!result.Success)
                return NotFound(result);

            return Ok(result);
        }

        [HttpPut("profile")]
        public async Task<ActionResult<GeneralResult>>
            UpdateProfile(
                UserProfileDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var result =
                await _userService.UpdateProfileAsync(
                    userId!,
                    dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("upload-profile-picture")]
        public async Task<ActionResult<GeneralResult<string>>>
            UploadProfilePicture(
                IFormFile file)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var result =
                await _userService.UpdateProfilePictureAsync(
                    userId!,
                    file);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("change-password")]
        public async Task<ActionResult<GeneralResult>>
            ChangePassword(
                ChangePasswordDto dto)
        {
            var userId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            var result =
                await _userService.ChangePasswordAsync(
                    userId!,
                    dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}