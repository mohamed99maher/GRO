using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class EnrollmentResponseDto
    {
       // public List<int> EnrollmentIds { get; set; } = new List<int>(); //
       // public List<int> CourseIds { get; set; } = new List<int>();
        public string StudentId { get; set; } = string.Empty;
          public int CourseId { get; set; }
          public int EnrollmentId { get; set; }

        public string CourseTitle { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty; // "Pending" or "Paid"
        public string TransactionId { get; set; } = string.Empty; 

        public string PaymentUrl { get; set; } = string.Empty;
        public DateTime EnrolledAt { get; set; }
    }
}
