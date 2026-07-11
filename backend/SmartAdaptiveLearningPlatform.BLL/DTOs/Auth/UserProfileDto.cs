namespace SmartAdaptiveLearningPlatform.BLL
{
    public record UserProfileDto(
        string FirstName,
        string LastName,
        string Email,
        string? Biography,
        string? JobTitle,
        string? Specialization,
        int YearsOfExperience,
        List<string> Skills,
        string? LinkedIn,
        string? Github,
        string? ProfilePictureUrl,
        bool EmailNotifications,
        bool NewEnrollments,
        bool NewReviews,
        bool EarningsUpdates,
        string? AdaptiveLevel = null,
        List<InterestDto>? Interests = null
    );

    public record InterestDto(
        int CategoryId,
        string CategoryName,
        string PreferredTopics
    );
}
