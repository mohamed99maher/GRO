using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorProfileReadDto
    {
        public int Id { get; set; }
        public string InstructorId { get; set; }
        public int YearsOfExperience { get; set; }
        public string SkillsJson { get; set; }
        public string? LinkedInUrl { get; set; }
        public string? GithubUrl { get; set; }
        public string? CurrentJobTitle { get; set; }
        public string? Bio { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
