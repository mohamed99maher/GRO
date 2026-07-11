namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UserDetailDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int CoursesCount { get; set; }
        public string JoinDate { get; set; } = string.Empty;
        public string LastSeen { get; set; } = string.Empty;
        public string? LastSeenSubtitle { get; set; }
        public bool IsActive { get; set; }
        public string? AvatarUrl { get; set; }

        public List<CertificateItemDto> Certificates { get; set; } = new();
        public List<RoadmapItemDto> Roadmaps { get; set; } = new();
        public List<LearningCourseItemDto> LearningCourses { get; set; } = new();
        public List<FeedbackItemDto> Feedbacks { get; set; } = new();
        public List<InstructorCourseProfileDto> InstructorCourses { get; set; } = new();

        public string? BriefBio { get; set; }
        public string? DemoVideoUrl { get; set; }
        public string? CvPdfPath { get; set; }
        public string? IdCardImageUrl { get; set; }
        public string? SelfieWithIdImageUrl { get; set; }
        public string? ScreeningReason { get; set; }
        public int? QualificationScore { get; set; }
    }

    public class CertificateItemDto
    {
        public string Name { get; set; } = string.Empty;
        public string Size { get; set; } = string.Empty;
    }

    public class RoadmapItemDto
    {
        public string Name { get; set; } = string.Empty;
        public int Progress { get; set; }
    }

    public class LearningCourseItemDto
    {
        public string Name { get; set; } = string.Empty;
        public int Progress { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Certificate { get; set; } = string.Empty;
    }

    public class FeedbackItemDto
    {
        public string CourseName { get; set; } = string.Empty;
        public string Reviewer { get; set; } = string.Empty;
        public string Comment { get; set; } = string.Empty;
        public string TimeAgo { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int Likes { get; set; }
    }

    public class InstructorCourseProfileDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public int StudentsCount { get; set; }
        public double? Rating { get; set; }
        public string LastUpdated { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
