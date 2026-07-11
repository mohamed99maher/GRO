using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorProfileUpdateDto
    {
        public int YearsOfExperience { get; set; }
        public string SkillsJson { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? CurrentJobTitle { get; set; }
        public string? Bio { get; set; }
    }
}
