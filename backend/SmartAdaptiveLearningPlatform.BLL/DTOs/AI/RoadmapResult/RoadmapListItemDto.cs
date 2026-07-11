namespace SmartAdaptiveLearningPlatform.BLL
{
    public class RoadmapListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public bool IsArchived { get; set; }
        public double ProgressPercentage { get; set; }
        public int TotalPhases { get; set; }
        public int CompletedPhases { get; set; }
        public DateTime LastAccessedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
