using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorPaymentMethod : IAuditableEntity
    {
        public int Id { get; set; }

        public string InstructorId { get; set; } = string.Empty;
        public ApplicationUser Instructor { get; set; } = null!;

        public string PaymentMethod { get; set; } = string.Empty;

        public string PaymentDetails { get; set; } = string.Empty;

        public bool IsDefault { get; set; } = false; // selected

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
