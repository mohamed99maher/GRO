namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamHistoryDto
    {
        public int HistoryId { get; set; }
        public int CategoryId { get; set; }
        public double Score { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public DateTime TakenAt { get; set; }
        public List<QuestionResultDto> Details { get; set; } 

    }
}
