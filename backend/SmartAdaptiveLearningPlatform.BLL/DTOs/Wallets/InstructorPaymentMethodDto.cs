using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class InstructorPaymentMethodDto
    {
        public int Id { get; set; }

        public string Method { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
    }
}
