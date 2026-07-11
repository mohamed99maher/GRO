using SmartAdaptiveLearningPlatform.DAL;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UpdateCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string Level { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public bool HasSubtitles { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<string> Prerequisites { get; set; } = new();
        public List<string> Outcomes { get; set; } = new();

        public string CouponCode { get; set; } = string.Empty;
        public int? Discount { get; set; }
        public int? MaxUses { get; set; }
        public bool IsFree { get; set; } = false;

        public bool Draft { get; set; } = true;
        public bool IsPublished { get; set; } = false;
        public string? PreviewVideoUrl { get; set; }

        public CourseReviewStatus ReviewStatus { get; set; } = CourseReviewStatus.None;
    }
}
