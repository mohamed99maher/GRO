using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentCartConfiguration : IEntityTypeConfiguration<StudentCart>
    {
        public void Configure(EntityTypeBuilder<StudentCart> builder)
        {
            builder.HasKey(sc => sc.Id);

            builder.HasOne(sc => sc.Student)
                .WithMany()
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(sc => sc.Course)
                .WithMany()
                .HasForeignKey(sc => sc.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(sc => new { sc.StudentId, sc.CourseId }).IsUnique();
        }
    }
}
