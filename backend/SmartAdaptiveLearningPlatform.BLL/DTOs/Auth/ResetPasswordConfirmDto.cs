namespace SmartAdaptiveLearningPlatform.BLL
{
    public record ResetPasswordConfirmDto(
        string UserId,
        string Token,
        string NewPassword
    );
}
