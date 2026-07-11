using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EditModuleDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public int DisplayOrder { get; set; }

        public List<EditLectureDto> Lectures { get; set; } = new();
    }
}
