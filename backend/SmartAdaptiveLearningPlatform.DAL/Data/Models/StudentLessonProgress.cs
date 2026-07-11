namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentLessonProgress
    {
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int LessonId { get; set; }
        public Lecture Lesson { get; set; } = null!;
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
