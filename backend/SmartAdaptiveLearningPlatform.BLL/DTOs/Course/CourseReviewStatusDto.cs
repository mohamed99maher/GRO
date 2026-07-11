namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseReviewStatusDto
    {
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? PreviewVideoUrl { get; set; }
        public bool Draft { get; set; }
        public bool IsPublished { get; set; }
        public string ReviewStatus { get; set; } = string.Empty;
        public string? AdminNotes { get; set; }
    }
}
