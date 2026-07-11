using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class GeneratedExamQuestionConfiguration : IEntityTypeConfiguration<GeneratedExamQuestion>
    {
        public void Configure(EntityTypeBuilder<GeneratedExamQuestion> builder)
        {
            builder.HasKey(g => g.Id);

            builder.Property(g => g.QuestionText)
                .IsRequired();

            builder.Property(g => g.OptionsJson)
                .IsRequired()
                .HasDefaultValue("[]");

            builder.Property(g => g.CorrectAnswer)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(g => g.Topic)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(g => g.IsCompleted)
                .HasDefaultValue(false);

        }
    }
}
