namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplicationDashboardDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Date { get; set; } = string.Empty;
        public int AiScore { get; set; }
        public string AiStatus { get; set; } = string.Empty;
        public string IdentityStatus { get; set; } = string.Empty;
        public string AdminAction { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
    }
}
