using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.BLL
{
    public class AdminWithdrawalRequestDto
    {
        public int Id { get; set; }
        public string InstructorId { get; set; } = string.Empty;
        public string InstructorFullName { get; set; } = string.Empty; 
        public decimal Amount { get; set; }
        public string PayoutMethod { get; set; } = string.Empty;
        public string PayoutDetails { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? AdminNotes { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ProcessedAt { get; set; }
    }
}
