using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EnrollmentRequestDto
    {
        public List<int> CourseIds { get; set; } = new List<int>();
        public int courseId { get; set; }

    }
}
