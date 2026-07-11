using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorCoursesSummaryDto
    {
        public int Published { get; set; }

        public int Draft { get; set; }

        public int UnderReview { get; set; }

        public int Archived { get; set; }
    }
}
