namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ChatResponseDto
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int LectureId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
