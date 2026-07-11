namespace SmartAdaptiveLearningPlatform.DAL
{ 
    public class InstructorApplication : IAuditableEntity
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;
        public string BriefBio { get; set; } = string.Empty;
        public string CvPdfPath { get; set; } = string.Empty;

        public string DemoVideoUrl {  get; set; } = string.Empty;
        public string IdCardImageUrl { get; set; } = string.Empty;
        public string SelfieWithIdImageUrl { get; set; } = string.Empty;

        public string Decision { get; set; } = "ManualReview"; // Approved, Rejected, ManualReview
        public int QualificationScore { get; set; } // AI score from 0 to 100
        public string ScreeningReason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
