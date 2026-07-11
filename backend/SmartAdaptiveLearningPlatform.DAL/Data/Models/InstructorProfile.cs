namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorProfile : IAuditableEntity
    {
        public int Id { get; set; }
        public string InstructorId { get; set; } = string.Empty;
        public ApplicationUser Instructor { get; set; } = null!;
        public int YearsOfExperience { get; set; }
        public string SkillsJson { get; set; } = "[]"; // Skills as JSON Array e.g., ["C#", "SQL"]
        public string? LinkedInUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? CurrentJobTitle { get; set; }
        public string? Specialization { get; set; }
        public string? Bio { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
