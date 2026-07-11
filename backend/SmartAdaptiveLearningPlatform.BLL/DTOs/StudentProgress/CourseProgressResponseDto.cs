namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseProgressResponseDto
    {
        public int CourseId { get; set; }
        public string CourseTitle { get; set; } = string.Empty;
        public decimal CurrentPercentage { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalLessons { get; set; }
        public List<LectureProgressDto> Lectures { get; set; } = new();
    }
}
