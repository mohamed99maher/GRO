namespace SmartAdaptiveLearningPlatform.DAL
{
    public class Question: IAuditableEntity
    {
        public int Id { get; set; }
        public int LectureId { get; set; }
        public Lecture Lecture { get; set; } = null!;
        public string QuestionText { get; set; } = string.Empty;
        public string OptionsJson { get; set; } = "[]"; // Four choices as JSON Array
        public string CorrectAnswer { get; set; } = string.Empty;
        public string Topic { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
