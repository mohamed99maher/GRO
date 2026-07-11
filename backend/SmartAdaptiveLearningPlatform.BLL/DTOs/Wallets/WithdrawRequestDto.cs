using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class WithdrawRequestDto
    {
        public string InstructorId { get; set; }
        public decimal Amount { get; set; }
        public string PayoutMethod { get; set; }
        public string PayoutDetails { get; set; }
    }
}
