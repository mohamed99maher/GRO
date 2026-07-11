namespace SmartAdaptiveLearningPlatform
{
    public abstract class BaseFilterParameters
    {
        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; }
    }
}
