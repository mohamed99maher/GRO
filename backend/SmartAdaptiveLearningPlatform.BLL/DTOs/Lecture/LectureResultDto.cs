namespace SmartAdaptiveLearningPlatform.BLL
{
    public class LectureResultDto
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public bool IsFreePreview { get; set; }
        public int DurationInMinutes { get; set; }
        public int DisplayOrder { get; set; }
        public string FullTranscript { get; set; } = string.Empty;
        public List<string> SummaryPoints { get; set; } = new();
        public MindMapNodeDto? MindMap { get; set; }
    }
}
