namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RefreshToken
    {
        public Guid Id { get; set; }

        // Store SHA-256 hash of the refresh token,
        public string TokenHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public DateTime ExpiresAt { get; set; }

        public DateTime? RevokedAt { get; set; }

        public string? DeviceName { get; set; }

        public string? IpAddress { get; set; }

        public string UserId { get; set; } = string.Empty;

        public ApplicationUser User { get; set; } = null!;

        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;

        public bool IsRevoked => RevokedAt.HasValue;

        public bool IsActive => !IsExpired && !IsRevoked;

    }
}