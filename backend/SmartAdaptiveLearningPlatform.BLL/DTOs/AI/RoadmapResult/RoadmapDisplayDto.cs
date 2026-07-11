namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapDisplayDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;

        public List<RoadmapStepDto> Steps { get; set; } = new();

        public bool IsCompleted { get; set; }
        public double? LastExamScore { get; set; }
        public string? StudentLevel { get; set; }
        public bool AllPhasesCompleted { get; set; }
        public string FinalExamStatus { get; set; } = "Locked"; // "Locked", "Available", "Passed", "Failed"
    }
}
