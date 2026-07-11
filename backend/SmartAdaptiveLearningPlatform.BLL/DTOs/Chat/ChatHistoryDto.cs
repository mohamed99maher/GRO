namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ChatHistoryDto
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public List<LectureChatGroupDto> Lectures { get; set; } = new();
    }

    public class LectureChatGroupDto
    {
        public int LectureId { get; set; }
        public string LectureTitle { get; set; } = string.Empty;
        public List<ChatMessageDto> Messages { get; set; } = new();
    }

    public class ChatMessageDto
    {
        public int Id { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
