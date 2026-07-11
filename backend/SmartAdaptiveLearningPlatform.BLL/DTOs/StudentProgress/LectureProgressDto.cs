namespace SmartAdaptiveLearningPlatform.BLL
{
    public class LectureProgressDto
    {
        public int LectureId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public bool IsWatched { get; set; }
    }
}
