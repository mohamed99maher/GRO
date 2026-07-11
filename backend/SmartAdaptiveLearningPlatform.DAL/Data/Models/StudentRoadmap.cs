namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentRoadmap : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string Title { get; set; } = string.Empty; // Roadmap title
        public string RoadmapStepsJson { get; set; } = "[]"; // Steps and their status (Skipped, In-Progress, Locked) as JSON
        public bool IsCompleted { get; set; }
        public bool IsArchived { get; set; } = false;
        public DateTime LastAccessedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public ICollection<RoadmapActivityLog> RoadmapActivityLogs { get; set; } = new List<RoadmapActivityLog>();
    }
}
