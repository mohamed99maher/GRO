using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateLectureDto
    {
        public int ModuleId { get; set; } 
        public string Title { get; set; } = string.Empty;
        public string VideoUrl { get; set; } = string.Empty;
        public bool IsFreePreview { get; set; }
        public int DurationInMinutes { get; set; }
        public int DisplayOrder { get; set; } = 1;

        public string FullTranscript { get; set; } = string.Empty;
        public string SummaryPointsJson { get; set; } = "[]";
    }
}
