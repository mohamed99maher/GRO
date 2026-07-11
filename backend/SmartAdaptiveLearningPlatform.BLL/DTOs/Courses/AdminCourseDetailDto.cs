namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AdminCourseDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string? ImageUrl { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public int TotalDurationInMinutes { get; set; }
        public decimal AverageRating { get; set; }
        public string InstructorName { get; set; } = string.Empty;
        public string InstructorEmail { get; set; } = string.Empty;
        public string? InstructorAvatarUrl { get; set; }
        public string? InstructorTitle { get; set; }
        public List<string> Outcomes { get; set; } = new();
        public List<string> Prerequisites { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<AdminModuleDetailDto> Modules { get; set; } = new();
    }

    public class AdminModuleDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public List<AdminLectureDetailDto> Lectures { get; set; } = new();
    }

    public class AdminLectureDetailDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DurationInMinutes { get; set; }
        public string? VideoUrl { get; set; }
        public bool IsFreePreview { get; set; }
        public int DisplayOrder { get; set; }
    }
}
