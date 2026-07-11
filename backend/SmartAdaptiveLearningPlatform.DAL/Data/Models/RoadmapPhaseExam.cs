namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapPhaseExam : IAuditableEntity
    {
        public int Id { get; set; }
        public int RoadmapId { get; set; }
        public StudentRoadmap Roadmap { get; set; } = null!;
        public int PhaseNumber { get; set; }
        public string ExamType { get; set; } = string.Empty; // "Topic", "Course", "Final"
        public Guid BatchId { get; set; }
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
        public string? TopicKeywordsJson { get; set; }
        public bool IsPassed { get; set; }
        public double? Score { get; set; }
        public DateTime? CompletedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
