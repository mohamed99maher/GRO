namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ChatRequestDto
    {
        public int CourseId { get; set; }
        public int LectureId { get; set; }
        public string Question { get; set; } = string.Empty;
    }
}
