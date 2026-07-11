namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseSuggestionDto
    {
        public int? CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? AuthorLabel { get; set; }
        public string? AuthorName { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public string? ImageBackgroundColor { get; set; }
        public string Views { get; set; } = "0 Views";
        public string LecturesCount { get; set; } = "0 lectures";
        public string TotalHours { get; set; } = "0 total hours";
        public decimal? Rating { get; set; }
        public string? OriginalPrice { get; set; }
        public string? Price { get; set; }
        public bool InCart { get; set; }
        public bool Saved { get; set; }
        public bool IsFromPlatform { get; set; }
        public string? ExternalLink { get; set; }
    }
}
