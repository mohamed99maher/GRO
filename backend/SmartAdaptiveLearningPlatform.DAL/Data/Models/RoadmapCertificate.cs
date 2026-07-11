namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapCertificate : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int RoadmapId { get; set; }
        public StudentRoadmap Roadmap { get; set; } = null!;
        public string CertificateCode { get; set; } = string.Empty;
        public string CertificateUrl { get; set; } = string.Empty;
        public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
