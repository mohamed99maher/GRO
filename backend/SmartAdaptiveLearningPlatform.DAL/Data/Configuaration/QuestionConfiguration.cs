using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class QuestionConfiguration : IEntityTypeConfiguration<Question>
    {
        public void Configure(EntityTypeBuilder<Question> builder)
        {
            builder.HasKey(q => q.Id);

            builder.Property(q => q.QuestionText)
                .IsRequired()
                .HasMaxLength(1000);

            builder.Property(q => q.OptionsJson)
                .IsRequired()
                .HasDefaultValue("[]");

            builder.Property(q => q.CorrectAnswer)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(q => q.Topic)
                .IsRequired()
                .HasMaxLength(250);

            builder.HasOne(q => q.Lecture)
                .WithMany(l => l.Questions)
                .HasForeignKey(q => q.LectureId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
