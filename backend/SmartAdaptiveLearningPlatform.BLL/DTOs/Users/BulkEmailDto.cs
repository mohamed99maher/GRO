namespace SmartAdaptiveLearningPlatform.BLL
{
    public class BulkEmailDto
    {
        public List<string> UserIds { get; set; } = new();
        public string Subject { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}
