namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PendingCourseReviewDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string InstructorId { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public DateTime SubmittedAt { get; set; }
    }
}
