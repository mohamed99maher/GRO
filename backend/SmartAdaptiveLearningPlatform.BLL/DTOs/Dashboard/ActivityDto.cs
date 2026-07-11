namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ActivityDto
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string? BoldText { get; set; }
        public string? TextSuffix { get; set; }
        public string? Role { get; set; }
        public string Time { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
