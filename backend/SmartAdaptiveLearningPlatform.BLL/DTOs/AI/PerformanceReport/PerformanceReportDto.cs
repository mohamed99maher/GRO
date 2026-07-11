namespace SmartAdaptiveLearningPlatform.BLL
{
    public class PerformanceReportDto
    {
        public string Summary { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = new();
        public List<string> Weaknesses { get; set; } = new();
        public string PersonalizedAdvice { get; set; } = string.Empty;
    }
}
