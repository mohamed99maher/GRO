using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseResponseDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public decimal ?OriginalPrice { get; set; }

        public string InstructorName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public string Level { get; set; } = string.Empty;      
        public string Language { get; set; } = string.Empty;   
        public int TotalDurationInMinutes { get; set; }
        public decimal AverageRating { get; set; }
        public int RatingCount { get; set; }
        public List<string> Tags { get; set; } = new();
        public string? InstructorTitle { get; set; }
    }
}
