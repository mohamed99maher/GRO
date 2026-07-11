namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AiSourceDto
    {
        public int Id { get; set; }
        public string TopicName { get; set; } = string.Empty;
        public string SourceName { get; set; } = string.Empty;
        public string SourceUrl { get; set; } = string.Empty;
        public int Requests { get; set; }
        public int Roadmaps { get; set; }
        public string SourceType { get; set; } = string.Empty;
    }
}
