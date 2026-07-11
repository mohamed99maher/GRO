namespace SmartAdaptiveLearningPlatform.DAL
{
    public class UserInterest : IAuditableEntity
    {
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public DateTime ChosenAt { get; set; } = DateTime.UtcNow;

        public string PreferredTopicsJson { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
