using Microsoft.AspNetCore.Identity;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ApplicationUser: IdentityUser, IAuditableEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? Bio { get; set; }
        public string? ProfilePictureUrl { get; set; }
        public bool EmailNotifications { get; set; } = true;
        public bool NewEnrollments { get; set; } = true;
        public bool NewReviews { get; set; } = true;
        public bool EarningsUpdates { get; set; } = true;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public InstructorProfile? InstructorProfile { get; set; }
        public InstructorApplication? InstructorApplication { get; set; }
        public InstructorWallet? InstructorWallet { get; set; }
        public ICollection<UserInterest> UserInterests { get; set; } = new List<UserInterest>();
        public ICollection<StudentRoadmap> Roadmaps { get; set; } = new List<StudentRoadmap>();
        public ICollection<CourseCertificate> Certificates { get; set; } = new List<CourseCertificate>();
        public ICollection<GeneratedExamQuestion> GeneratedExamQuestions { get; set; } = new List<GeneratedExamQuestion>();
        public ICollection<RoadmapActivityLog> RoadmapActivityLogs { get; set; } = new List<RoadmapActivityLog>();
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
        public ICollection<EmailOtp> EmailOtps { get; set; } = new List<EmailOtp>();
        public ICollection<StudentLessonProgress> LessonProgresses { get; set; } = new List<StudentLessonProgress>();
        public ICollection<StudentCourseProgress> CourseProgresses { get; set; } = new List<StudentCourseProgress>();
        public ICollection<InstructorPaymentMethod> PaymentMethods { get; set; } = new List<InstructorPaymentMethod>();
    }
}
