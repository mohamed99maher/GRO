namespace SmartAdaptiveLearningPlatform.BLL
{
public record TokenDto(
    string AccessToken,
    string RefreshToken,
    int ExpiresInMinutes,
    string TokenType = "Bearer",
    string FirstName = "",
    string LastName = "",
    string? ProfilePictureUrl = null);
}
