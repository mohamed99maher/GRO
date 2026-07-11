namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapRootResponse
    {
        public List<RoadmapStepDto> RecommendedRoadmap { get; set; } = new();
    }
    public class RoadmapStepDto
    {
        public int StepNumber { get; set; }
        public string PhaseName { get; set; } = string.Empty;
        public string Objective { get; set; } = string.Empty;
        public int EstimatedTimeInHours { get; set; }
        public List<string> SpecificTopics { get; set; } = new();
        public string LearningAdvice { get; set; } = string.Empty;
        public List<string> RecommendedKeywords { get; set; } = new();
        public List<CourseSuggestionDto> SuggestedCourses { get; set; } = new();
        public string PhaseType { get; set; } = "Learning"; // "Learning", "Exam", "FinalExam"
        public int? RequiredCourseId { get; set; }
        public double RequiredCourseProgress { get; set; } = 70;
        public string PhaseStatus { get; set; } = "Locked"; // "Locked", "Available", "Completed", "Failed"
    }
}
