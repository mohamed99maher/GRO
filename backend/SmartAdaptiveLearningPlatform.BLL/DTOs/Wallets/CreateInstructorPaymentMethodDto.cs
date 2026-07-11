using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{ 
    public class CreateInstructorPaymentMethodDto
    {
        public string Method { get; set; } = string.Empty;

        public string Details { get; set; } = string.Empty;

        public bool IsDefault { get; set; }
    }
}
