using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorApplicationConfiguration : IEntityTypeConfiguration<InstructorApplication>
    {
        public void Configure(EntityTypeBuilder<InstructorApplication> builder)
        {
            builder.HasKey(ia => ia.Id);

            builder.HasOne(ia => ia.User)
                   .WithOne(u => u.InstructorApplication)
                   .HasForeignKey<InstructorApplication>(ia => ia.UserId) // 🎯 Removed <int> from here
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Property(ia => ia.BriefBio)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(ia => ia.CvPdfPath)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(ia => ia.Decision)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("ManualReview");

            builder.ToTable(t => t.HasCheckConstraint("CK_App_Score_Range", "[QualificationScore] BETWEEN 0 AND 100"));
        }
    }
}
