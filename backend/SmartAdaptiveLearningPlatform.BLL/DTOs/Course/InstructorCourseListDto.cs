using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
   public class InstructorCourseListDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? ImageUrl { get; set; }

        public int StudentsCount { get; set; }

        public decimal Rating { get; set; }

        public decimal Revenue { get; set; }

        public string Status { get; set; } = string.Empty;

        public decimal Price { get; set; }
        public int LessonsCount { get; set; }
    }
}
