namespace SmartAdaptiveLearningPlatform.BLL
{
    public class QuestionResultDto
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } // Added text to display in Review
        public string SelectedAnswer { get; set; } // Student's answer
        public string CorrectAnswer { get; set; }   // Correct answer
        public bool IsCorrect { get; set; }         // Correct or incorrect
    }
}
