using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CourseLeaderboardDto
    {
        public int Rank { get; set; }

        public string CourseName { get; set; } = string.Empty;

        public int Students { get; set; }

        public decimal Rating { get; set; }

        public decimal Earnings { get; set; }
    }
}
