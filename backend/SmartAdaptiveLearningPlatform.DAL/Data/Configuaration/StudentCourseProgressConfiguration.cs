using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentCourseProgressConfiguration : IEntityTypeConfiguration<StudentCourseProgress>
    {
        public void Configure(EntityTypeBuilder<StudentCourseProgress> builder)
        {
            builder.HasKey(scp => scp.Id);

            builder.Property(scp => scp.CurrentPercentage)
                .HasColumnType("decimal(5,2)")
                .HasDefaultValue(0m);

            builder.HasIndex(scp => new { scp.StudentId, scp.CourseId }).IsUnique();

            builder.HasOne(scp => scp.Student)
                .WithMany(u => u.CourseProgresses)
                .HasForeignKey(scp => scp.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(scp => scp.Course)
                .WithMany(c => c.StudentProgresses)
                .HasForeignKey(scp => scp.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
