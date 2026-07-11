namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamResultDto
    {
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public double ScorePercentage { get; set; }
        public List<QuestionResultDto> Results { get; set; }
    }
}
