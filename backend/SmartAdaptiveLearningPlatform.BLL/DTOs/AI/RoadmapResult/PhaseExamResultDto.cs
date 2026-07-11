namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PhaseExamResultDto
    {
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double ScorePercentage { get; set; }
        public bool IsPassed { get; set; }
        public string Message { get; set; } = string.Empty;
        public List<QuestionResultDto> Results { get; set; } = new();
    }
}
