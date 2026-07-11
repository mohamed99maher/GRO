namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentExamHistory
    {
        public Guid BatchId { get; set; }
        public int Id { get; set; }
        public string StudentId { get; set; }
        public int CategoryId { get; set; }
        public double ScorePercentage { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public string DetailedResultsJson { get; set; }
        public DateTime TakenAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<ExamQuestionResult> QuestionResults { get; set; } = new List<ExamQuestionResult>();
    }
}
