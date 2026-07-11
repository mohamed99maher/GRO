namespace SmartAdaptiveLearningPlatform.BLL
{
    public class DiagnosticExamQuestionDto
    {
        public int Id { get; set; }
        public Guid BatchId { get; set; }
        public string Topic { get; set; } = string.Empty;
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
    }
}
