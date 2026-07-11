using SmartAdaptiveLearningPlatform.BLL;
using SmartAdaptiveLearningPlatform.DAL;
using System.Security.Claims;

public interface ITokenService
{
    string GenerateAccessToken(
        ApplicationUser user,
        IList<string> roles);

    string GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);

    ClaimsPrincipal GetPrincipalFromExpiredToken(
        string accessToken);
}