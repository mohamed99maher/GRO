namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ExamQuestionResult
    {
        public int Id { get; set; }
        public int HistoryId { get; set; } 
        public int QuestionId { get; set; }
        public string SelectedAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public bool IsCorrect { get; set; }
    }
}
