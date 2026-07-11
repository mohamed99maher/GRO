namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentCourseProgress
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public decimal CurrentPercentage { get; set; }
    }
}
