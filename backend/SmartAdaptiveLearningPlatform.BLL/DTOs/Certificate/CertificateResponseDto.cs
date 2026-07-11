using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class CertificateResponseDto
    {
        public int CertificateId { get; set; }
        public string ?CertificateCode { get; set; }
        public DateTime Date { get; set; }
        public string ?DownloadUrl { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        //public string InstructorName { get; set; } = string.Empty;

    }
}
