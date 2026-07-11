namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public int LectureId { get; set; }
        public string Question { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ApplicationUser Student { get; set; } = null!;
        public Course Course { get; set; } = null!;
        public Lecture Lecture { get; set; } = null!;
    }
}
