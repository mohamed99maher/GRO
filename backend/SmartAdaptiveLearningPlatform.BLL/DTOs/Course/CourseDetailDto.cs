using System.Text.Json;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string? ImageUrl { get; set; }
        public string Description { get; set; } = string.Empty;
        public string InstructorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int TotalDurationInMinutes { get; set; }
        public decimal AverageRating { get; set; }
        public int RatingCount { get; set; }
        public int ViewCount { get; set; }
        public int FreePreviewCount { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<string> Prerequisites { get; set; } = new();
        public List<string> Outcomes { get; set; } = new();
        public string? InstructorTitle { get; set; }
        public bool HasAccess { get; set; }
        public List<ModuleDetailDto> Modules { get; set; } = new();
    }
}
