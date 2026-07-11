using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateCourseDto
    {
        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public string Level { get; set; } = "AllLevels";
        public string Language { get; set; } = "Arabic";
        public bool HasSubtitles { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? CouponCode { get; set; }
        public int? Discount { get; set; }
        public int? MaxUses { get; set; }
        public List<string> Tags { get; set; } = new();
        public List<string> Prerequisites { get; set; } = new();
        public List<string> Outcomes { get; set; } = new();
    }
}
