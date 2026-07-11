namespace SmartAdaptiveLearningPlatform.BLL
{
    public record ChangePasswordDto(
        string CurrentPassword,
        string NewPassword
    );
}
