using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorMyCoursesResponseDto
    {
        public int PublishedCount { get; set; }

        public int DraftCount { get; set; }

        public int UnderReviewCount { get; set; }

        public int ArchivedCount { get; set; }

        public List<InstructorCourseListDto> Courses { get; set; } = new();
    }
}
