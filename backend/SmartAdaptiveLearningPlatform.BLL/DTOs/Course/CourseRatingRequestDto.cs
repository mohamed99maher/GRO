using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseRatingRequestDto
    {
        [Required]
        public int CourseId { get; set; }

        [Range(1, 5, ErrorMessage = "Rating Should Be From 1 to 5")]
        public int Stars { get; set; }

        public string? ReviewComment { get; set; }
    }
}
