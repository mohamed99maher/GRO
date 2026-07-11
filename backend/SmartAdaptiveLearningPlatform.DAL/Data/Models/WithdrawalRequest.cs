namespace SmartAdaptiveLearningPlatform.DAL
{
    public class WithdrawalRequest : IAuditableEntity
    {
        public int Id { get; set; }
        public string InstructorId { get; set; } = string.Empty;
        public ApplicationUser Instructor { get; set; } = null!;
        public decimal Amount { get; set; }
        public string PayoutMethod { get; set; } = string.Empty; // VodafoneCash, BankTransfer
        public string PayoutDetails { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
        public string? AdminNotes { get; set; }
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ProcessedAt { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
