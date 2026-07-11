using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CreateModuleDto
    {
        public string Title { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public int DisplayOrder { get; set; } = 1;
    }
}
