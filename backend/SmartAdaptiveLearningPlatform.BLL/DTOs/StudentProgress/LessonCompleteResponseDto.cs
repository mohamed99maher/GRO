namespace SmartAdaptiveLearningPlatform.BLL
{
    public class LessonCompleteResponseDto
    {
        public int LessonId { get; set; }
        public bool IsCompleted { get; set; }
        public decimal CurrentCoursePercentage { get; set; }
    }
}
