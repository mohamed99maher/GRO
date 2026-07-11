using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentLessonProgressConfiguration : IEntityTypeConfiguration<StudentLessonProgress>
    {
        public void Configure(EntityTypeBuilder<StudentLessonProgress> builder)
        {
            builder.HasKey(slp => new { slp.StudentId, slp.LessonId });

            builder.Property(slp => slp.IsCompleted)
                .HasDefaultValue(true);

            builder.HasOne(slp => slp.Student)
                .WithMany(u => u.LessonProgresses)
                .HasForeignKey(slp => slp.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(slp => slp.Lesson)
                .WithMany(l => l.StudentProgresses)
                .HasForeignKey(slp => slp.LessonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
