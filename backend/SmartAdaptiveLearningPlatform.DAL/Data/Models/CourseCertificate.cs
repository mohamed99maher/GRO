namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseCertificate : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public string CertificateCode { get; set; } = string.Empty; // Unique verification code
        public string CertificateUrl { get; set; } = string.Empty; // PDF file URL
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
