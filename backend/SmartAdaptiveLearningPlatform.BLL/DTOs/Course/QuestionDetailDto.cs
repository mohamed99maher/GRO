namespace SmartAdaptiveLearningPlatform.BLL
{
    public class QuestionDetailDto
    {
        public int Id { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public List<string> Options { get; set; } = new();
        public string Topic { get; set; } = string.Empty;
    }
}
