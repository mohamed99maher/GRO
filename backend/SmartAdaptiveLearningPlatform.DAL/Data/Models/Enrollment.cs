namespace SmartAdaptiveLearningPlatform.DAL
{
    public class Enrollment : IAuditableEntity
    {
        public int Id { get; set; }
        public string StudentId { get; set; } = string.Empty;
        public ApplicationUser Student { get; set; } = null!;
        public int CourseId { get; set; }
        public Course Course { get; set; } = null!;
        public string PaymentStatus { get; set; } = "Pending"; // Paid, Pending, Failed
        public string TransactionId { get; set; } = string.Empty; // Transaction code from payment gateway
        public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
