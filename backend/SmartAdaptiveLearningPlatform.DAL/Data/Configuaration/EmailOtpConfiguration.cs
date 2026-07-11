using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL.Configurations
{
    public class EmailOtpConfiguration
        : IEntityTypeConfiguration<EmailOtp>
    {
        public void Configure(
            EntityTypeBuilder<EmailOtp> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.CodeHash)
                .IsRequired()
                .HasMaxLength(64);

            builder.Property(x => x.CreatedAt)
                .IsRequired();

            builder.Property(x => x.ExpiresAt)
                .IsRequired();

            builder.Property(x => x.Attempts)
                .HasDefaultValue(0);

            builder.HasIndex(x => x.UserId);

            builder.HasOne(x => x.User)
                .WithMany(x => x.EmailOtps)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}