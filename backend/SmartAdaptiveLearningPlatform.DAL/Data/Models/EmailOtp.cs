namespace SmartAdaptiveLearningPlatform.DAL
{
    public class EmailOtp
    {
        public Guid Id { get; set; }

        // Store SHA-256 hash of the 6-digit code, never the raw code
        public string CodeHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? UsedAt { get; set; }

        public int Attempts { get; set; }

        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        public bool IsUsed => UsedAt.HasValue;

        public bool IsActive => !IsExpired && !IsUsed;
    }
}