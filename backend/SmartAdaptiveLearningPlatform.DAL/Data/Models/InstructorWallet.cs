namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorWallet : IAuditableEntity
    {
        public int Id { get; set; }
        public string InstructorId { get; set; } = string.Empty;
        public ApplicationUser Instructor { get; set; } = null!;
        public decimal TotalEarnings { get; set; } = 0.00m;
        public decimal CurrentBalance { get; set; } = 0.00m;
        public decimal? PendingBalance { get; set; } = 0.00m;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
