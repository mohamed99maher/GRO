using SmartAdaptiveLearningPlatform.Common;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IAuthService
    {
        Task<GeneralResult> RegisterAsync(RegisterDto dto);
        Task<GeneralResult> LogoutAsync(LogoutDto dto);

        Task<GeneralResult<TokenDto>> LoginAsync(LoginDto dto);
        Task<GeneralResult<TokenDto>> GoogleLoginAsync(GoogleLoginDto dto);
        Task<GeneralResult> SendEmailConfirmationAsync(string email);

        Task<GeneralResult> ConfirmEmailAsync(
            VerifyEmailOtpDto dto);
        Task<GeneralResult<TokenDto>> RefreshTokenAsync(RefreshTokenDto dto);
        Task<GeneralResult> ResendEmailConfirmationAsync(ResendEmailConfirmationDto dto);
        Task<GeneralResult> ForgotPasswordAsync(ForgotPasswordDto dto);
        Task<GeneralResult> ResetPasswordAsync(ResetPasswordConfirmDto dto);
    }
}