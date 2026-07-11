using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorDashboardOverviewDto
    {
        public string FirstName { get; set; } = string.Empty;

        public int TotalCourses { get; set; }

        public decimal AverageRating { get; set; }

        public int TotalStudents { get; set; }

        public decimal TotalEarnings { get; set; }
    }
}