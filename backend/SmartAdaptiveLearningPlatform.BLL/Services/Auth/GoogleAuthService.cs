using Google.Apis.Auth;
using Microsoft.Extensions.Options;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class GoogleAuthService : IGoogleAuthService
    {
        private readonly GoogleAuthSettings _settings;

        public GoogleAuthService(
            IOptions<GoogleAuthSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task<GoogleJsonWebSignature.Payload>
            ValidateTokenAsync(string idToken)
        {
            return await GoogleJsonWebSignature.ValidateAsync(
                idToken,
                new GoogleJsonWebSignature.ValidationSettings
                {
                    Audience = new[]
                    {
                    _settings.ClientId
                    }
                });
        }
    }
}
