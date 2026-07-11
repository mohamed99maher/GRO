using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorProfileConfiguration : IEntityTypeConfiguration<InstructorProfile>
    {
        public void Configure(EntityTypeBuilder<InstructorProfile> builder)
        {
            builder.HasKey(ip => ip.Id);
            builder.HasIndex(ip => ip.InstructorId)
                .IsUnique(); // One-to-One

            builder.Property(ip => ip.YearsOfExperience)
                .IsRequired()
                .HasDefaultValue(0);

            builder.Property(ip => ip.SkillsJson)
                .IsRequired()
                .HasDefaultValue("[]");

            builder.Property(ip => ip.LinkedInUrl)
                .HasMaxLength(500);

            builder.Property(ip => ip.GithubUrl)
                .HasMaxLength(500);

            builder.Property(ip => ip.CurrentJobTitle)
            .HasMaxLength(150);

            builder.Property(ip => ip.Specialization)
                .HasMaxLength(150);

            builder.Property(ip => ip.Bio)
                .HasMaxLength(2000);

            builder.HasOne(ip => ip.Instructor)
                .WithOne(u => u.InstructorProfile)
                .HasForeignKey<InstructorProfile>(ip => ip.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Exp_Positive", "[YearsOfExperience] >= 0"));
        }
    }
}
