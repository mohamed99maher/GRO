namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EnrolledCourseResponseDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string? InstructorTitle { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int TotalDurationInMinutes { get; set; }
        public decimal AverageRating { get; set; }
        public int RatingCount { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime EnrolledAt { get; set; }
    }
}
