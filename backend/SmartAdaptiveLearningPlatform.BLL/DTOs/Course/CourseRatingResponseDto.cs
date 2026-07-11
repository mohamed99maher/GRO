namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseRatingResponseDto
    {
        public int Id { get; set; }
        public int Stars { get; set; }
        public string? ReviewComment { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
