namespace SmartAdaptiveLearningPlatform.BLL
{
    public interface IEmailService
    {
        Task SendEmailAsync(
            string to,
            string subject,
            string htmlBody);
    }
}
