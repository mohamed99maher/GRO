namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WishlistItemResponseDto
    {
        public int WishlistId { get; set; }
        public int CourseId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string? InstructorName { get; set; }
        public decimal? AverageRating { get; set; }
        public int? RatingCount { get; set; }
        public int? TotalDurationInMinutes { get; set; }
        public int? ViewCount { get; set; }
        public int? ModuleCount { get; set; }
    }
}
