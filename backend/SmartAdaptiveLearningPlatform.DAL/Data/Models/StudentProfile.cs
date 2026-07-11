namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentProfile : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public string AdaptiveLevel { get; set; } = "Beginner"; // Beginner, Intermediate, Advanced
        public string StrengthsJson { get; set; } = "[]"; // Strength topics
        public string WeaknessesJson { get; set; } = "[]"; // Weakness topics

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
