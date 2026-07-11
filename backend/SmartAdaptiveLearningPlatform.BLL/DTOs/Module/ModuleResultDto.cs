using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class ModuleResultDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DisplayOrder { get; set; }
        public int  CourseId { get; set; }

        public ICollection<LectureResultDto> Lectures { get; set; } = new List<LectureResultDto>();
    }
}
