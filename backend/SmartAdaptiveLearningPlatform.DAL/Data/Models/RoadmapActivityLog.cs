namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapActivityLog : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int RoadmapId { get; set; }
        public StudentRoadmap Roadmap { get; set; } = null!;
        public int PhaseNumber { get; set; }
        public string ActionTaken { get; set; } = string.Empty; // 'Skipped', 'Completed'
        public string? Reason { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
