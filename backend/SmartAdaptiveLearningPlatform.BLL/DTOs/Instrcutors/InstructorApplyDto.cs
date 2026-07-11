using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorApplyDto
    {
        [JsonIgnore]
        public string UserId { get; set; } = string.Empty;
        //public string Email { get; set; } = string.Empty; 
        public string Bio { get; set; } = string.Empty;
        public IFormFile? Cv { get; set; } 

        public IFormFile? DemoVideo { get; set; }
        public IFormFile? IdCardImage { get; set; }
        public IFormFile? SelfieWithIdImage {  get; set; }
    }
}
