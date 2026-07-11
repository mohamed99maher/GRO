namespace SmartAdaptiveLearningPlatform.BLL
{
    public record RegisterDto(
        string FirstName,
        string LastName,
        string Email,
        string UserName,
        string Password
    );
}
