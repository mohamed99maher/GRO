using Microsoft.AspNetCore.Mvc;
using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.API
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<GeneralResult>> Register(RegisterDto dto)
        {
            var result =
                await _authService.RegisterAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<ActionResult<GeneralResult<TokenDto>>> Login(LoginDto dto)
        {
            var result =
                await _authService.LoginAsync(dto);

            if (!result.Success)
                return Unauthorized(result);

            return Ok(result);
        }

        [HttpPost("google-login")]
        public async Task<IActionResult> GoogleLogin(GoogleLoginDto dto)
        {
            var result =
                await _authService
                    .GoogleLoginAsync(dto);

            return result.Success
                ? Ok(result)
                : BadRequest(result);
        }
        [HttpPost("refresh")]
        public async Task<ActionResult<GeneralResult<TokenDto>>> Refresh(RefreshTokenDto dto)
        {
            var result = await _authService.RefreshTokenAsync(dto);

            if (!result.Success)
                return Unauthorized(result);

            return Ok(result);
        }
        [HttpPost("logout")]
        public async Task<ActionResult<GeneralResult>> Logout(LogoutDto dto)
        {
            var result = await _authService.LogoutAsync(dto);

            if (!result.Success)
                return Unauthorized(result);

            return Ok(result);
        }
        [HttpPost("resend-email-confirmation")]
        public async Task<ActionResult<GeneralResult>> ResendEmailConfirmation(ResendEmailConfirmationDto dto)
        {
            var result =
                await _authService.ResendEmailConfirmationAsync(dto);

            if (!result.Success)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }
        [HttpPost("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(VerifyEmailOtpDto dto)
        {
            var result =
                await _authService.ConfirmEmailAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
        [HttpPost("forgot-password")]
        public async Task<ActionResult<GeneralResult>> ForgotPassword(ForgotPasswordDto dto)
        {
            var result = await _authService.ForgotPasswordAsync(dto);
            return Ok(result);
        }
        //For Testing Only till we have a frontend
        [HttpGet("reset-password")]
        public IActionResult ResetPasswordPage(string userId, string token)
        {
            return Ok(new
            {
                UserId = userId,
                Token = token,
                Message = "Use these values to call POST /api/auth/reset-password."
            });
        }

        [HttpPost("reset-password")]
        public async Task<ActionResult<GeneralResult>> ResetPassword(ResetPasswordConfirmDto dto)
        {
            var result = await _authService.ResetPasswordAsync(dto);

            if (!result.Success)
                return BadRequest(result);

            return Ok(result);
        }
    }
}