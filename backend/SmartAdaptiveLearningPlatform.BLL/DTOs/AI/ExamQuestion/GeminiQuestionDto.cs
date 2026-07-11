namespace SmartAdaptiveLearningPlatform.BLL
{
    public class GeminiQuestionDto
    {
        public string QuestionText { get; set; } = string.Empty;
        public string OptionsJson { get; set; } = string.Empty; 
        public string CorrectAnswer { get; set; } = string.Empty;
        public int PhaseNumber { get; set; }
    }
}
