using System.ComponentModel.DataAnnotations;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UpdateCourseRatingDto
    {
        [Range(1, 5, ErrorMessage = "Rating Should Be From 1 to 5")]
        public int Stars { get; set; }

        public string? ReviewComment { get; set; }
    }
}
