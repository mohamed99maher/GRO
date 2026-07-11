namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapResultDto
    {
        public string AnalyticalSummary { get; set; } = string.Empty;
        public List<string> Strengths { get; set; } = new();
        public List<string> Weaknesses { get; set; } = new();
        public List<RoadmapStepDto> RecommendedRoadmap { get; set; } = new();
    }
}
