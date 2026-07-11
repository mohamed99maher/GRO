using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EditLectureDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? VideoUrl { get; set; }

        public int DurationInMinutes { get; set; }

        public int DisplayOrder { get; set; }

        public bool IsFreePreview { get; set; }
    }
}
