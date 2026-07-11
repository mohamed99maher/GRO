using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplicationResponseDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string BriefBio { get; set; }
        public string CvPdfPath { get; set; }

        public string DemoVideoUrl { get; set; } = string.Empty;
        public string IdCardImageUrl { get; set; } = string.Empty;
        public string SelfieWithIdImageUrl { get; set; } = string.Empty;

        public int QualificationScore { get; set; }
        public string ScreeningReason { get; set; }
        public string Decision { get; set; }
    }
}
