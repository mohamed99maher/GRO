namespace SmartAdaptiveLearningPlatform.BLL
{
    public class DashboardStatsDto
    {
        public int TotalUsers { get; set; }
        public int TotalStudents { get; set; }
        public int TotalInstructors { get; set; }
        public int PublishedCourses { get; set; }
        public int PendingCourses { get; set; }
        public int InstructorApplications { get; set; }
        public DashboardTrendDto Trends { get; set; } = new();
    }

    public class DashboardTrendDto
    {
        public string UsersPercent { get; set; } = "+0%";
        public string StudentsPercent { get; set; } = "+0%";
        public string InstructorsPercent { get; set; } = "+0%";
        public string CoursesPercent { get; set; } = "+0%";
    }
}
