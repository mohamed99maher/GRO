using Google.Apis.Auth;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IGoogleAuthService
    {
        Task<GoogleJsonWebSignature.Payload> ValidateTokenAsync(
            string idToken);
    }
}
