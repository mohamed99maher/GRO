namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ExamPerformanceReport : IAuditableEntity
    {
        public int Id { get; set; }
        public int HistoryId { get; set; } // Link to exam
        public string StudentId { get; set; }
        public string ReportJson { get; set; } // Full report from AI
        public DateTime GeneratedAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}