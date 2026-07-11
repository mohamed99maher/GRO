namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapProgressDto
    {
        public int RoadmapId { get; set; }
        public int PhaseNumber { get; set; }
        public string Action { get; set; } = string.Empty; // 'Completed' or 'Skipped'
        public string? Reason { get; set; }
    }
}
