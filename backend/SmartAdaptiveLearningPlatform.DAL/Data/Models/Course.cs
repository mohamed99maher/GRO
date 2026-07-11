using System.Reflection;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class Course : IAuditableEntity
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; } = 0.0m;
        public decimal? OriginalPrice { get; set; }
        public int ViewCount { get; set; } = 0;
        public string? ImageUrl { get; set; }

        public CourseLevel Level { get; set; } = CourseLevel.AllLevels;
        public CourseLanguage Language { get; set; } = CourseLanguage.Arabic;
        public decimal AverageRating { get; set; } = 0;
        public int RatingCount { get; set; } = 0;
        public bool HasSubtitles { get; set; } = false;
        public int TotalDurationInMinutes { get; set; } = 0;
        public string? Description { get; set; } = string.Empty;

        public string InstructorId { get; set; } = string.Empty;
        public ApplicationUser Instructor { get; set; } = null!;
        public int? CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public bool Draft { get; set; } = true;
        public bool IsPublished { get; set; } = false;
        public string? PreviewVideoUrl {  get; set; }
        public bool IsFree { get; set; } = false;

        public string CouponCode { get; set; } = string.Empty;
        public int? Discount { get; set; }
        public int? MaxUses { get; set; }

        public CourseReviewStatus ReviewStatus { get; set; } = CourseReviewStatus.None;
        public string? AdminNotes { get; set; }

        // Navigation Properties
        public ICollection<Lecture> Lectures { get; set; } = new List<Lecture>();

        public ICollection<CourseRating> Ratings { get; set; } = new List<CourseRating>();

        public ICollection<Module> Modules { get; set; } = new List<Module>();

        public ICollection<CourseTag> CourseTags { get; set; } = new List<CourseTag>();
        public ICollection<CoursePrerequisite> Prerequisites { get; set; } = new List<CoursePrerequisite>();
        public ICollection<CourseOutcome> Outcomes { get; set; } = new List<CourseOutcome>();
        public ICollection<StudentCourseProgress> StudentProgresses { get; set; } = new List<StudentCourseProgress>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
