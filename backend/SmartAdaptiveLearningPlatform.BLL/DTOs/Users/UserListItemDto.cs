namespace SmartAdaptiveLearningPlatform.BLL
{
    public class UserListItemDto
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public int CoursesCount { get; set; }
        public string JoinDate { get; set; } = string.Empty;
        public string LastSeen { get; set; } = string.Empty;
        public string? LastSeenSubtitle { get; set; }
        public bool IsActive { get; set; }
        public string? AvatarUrl { get; set; }
    }
}
