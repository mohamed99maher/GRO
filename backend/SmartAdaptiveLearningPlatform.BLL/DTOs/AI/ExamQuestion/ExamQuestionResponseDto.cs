namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ExamQuestionResponseDto
    {
        public int QuestionId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Choices { get; set; } = new();
    }
}
