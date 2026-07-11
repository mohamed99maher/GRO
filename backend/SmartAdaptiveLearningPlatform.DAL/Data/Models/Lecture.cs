namespace SmartAdaptiveLearningPlatform.DAL
{
    public class Lecture : IAuditableEntity
    {
        public int Id { get; set; }

        public int ModuleId { get; set; }
        public Module Module { get; set; } = null!;
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public string FullTranscript { get; set; } = string.Empty;
        public string SummaryPointsJson { get; set; } = "[]";
        public string MindMapJson { get; set; } = "{}";
        public bool IsFreePreview { get; set; }
        public int DurationInMinutes { get; set; }
        public int DisplayOrder { get; set; } 
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<StudentLessonProgress> StudentProgresses { get; set; } = new List<StudentLessonProgress>();
    }
}
