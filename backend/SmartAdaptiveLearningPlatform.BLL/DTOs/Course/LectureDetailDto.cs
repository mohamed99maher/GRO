namespace SmartAdaptiveLearningPlatform.BLL
{
    public class LectureDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? VideoUrl { get; set; }
        public bool IsFreePreview { get; set; }
        public bool IsLocked { get; set; }
        public int DurationInMinutes { get; set; }
        public int DisplayOrder { get; set; }
        public List<QuestionDetailDto> Questions { get; set; } = new();
    }
}
