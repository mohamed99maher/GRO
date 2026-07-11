namespace SmartAdaptiveLearningPlatform.DAL
{
    public class GeneratedExamQuestion : IAuditableEntity
    {
        public int Id { get; set; }
        public Guid BatchId { get; set; } // New batch identifier
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public string QuestionText { get; set; } = string.Empty;
        public string OptionsJson { get; set; } = "[]";
        public string CorrectAnswer { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
