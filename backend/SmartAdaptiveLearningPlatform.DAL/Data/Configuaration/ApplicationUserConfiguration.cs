using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ApplicationUserConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.LastName)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Bio)
                .HasMaxLength(2000);

            builder.Property(u => u.ProfilePictureUrl)
                .HasMaxLength(500);

            builder.Property(u => u.EmailNotifications)
                .HasDefaultValue(true);

            builder.Property(u => u.NewEnrollments)
                .HasDefaultValue(true);

            builder.Property(u => u.NewReviews)
                .HasDefaultValue(true);

            builder.Property(u => u.EarningsUpdates)
                .HasDefaultValue(true);
        }
    }
}
