using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
    {
        public void Configure(EntityTypeBuilder<ChatMessage> builder)
        {
            builder.HasKey(m => m.Id);

            builder.Property(m => m.Question)
                .IsRequired();

            builder.Property(m => m.Answer)
                .IsRequired();

            builder.Property(m => m.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");

            builder.HasOne(m => m.Student)
                .WithMany()
                .HasForeignKey(m => m.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.Course)
                .WithMany()
                .HasForeignKey(m => m.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(m => m.Lecture)
                .WithMany()
                .HasForeignKey(m => m.LectureId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(m => new { m.StudentId, m.CourseId, m.LectureId });
        }
    }
}
