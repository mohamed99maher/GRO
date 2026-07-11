using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentProfileConfiguration : IEntityTypeConfiguration<StudentProfile>
    {
        public void Configure(EntityTypeBuilder<StudentProfile> builder)
        {
            builder.HasKey(sp => sp.Id);
            builder.Property(sp => sp.AdaptiveLevel)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Beginner");

            builder.HasOne(sp => sp.Course)
                .WithMany()
                .HasForeignKey(sp => sp.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
