using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class LectureConfiguration : IEntityTypeConfiguration<Lecture>
    {
        public void Configure(EntityTypeBuilder<Lecture> builder)
        {
            builder.HasKey(l => l.Id);

            builder.Property(l => l.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(l => l.VideoUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(l => l.FullTranscript)
                .IsRequired();

            builder.Property(l => l.SummaryPointsJson)
                .IsRequired()
                .HasDefaultValue("[]");

            builder.Property(l => l.MindMapJson)
                .IsRequired()
                .HasDefaultValue("{}");

            builder.Property(l => l.IsFreePreview)
                .HasDefaultValue(false);

            builder.Property(l => l.DisplayOrder)
                .HasDefaultValue(1);

            builder.HasOne(l => l.Module)
                .WithMany(m => m.Lectures)
                .HasForeignKey(l => l.ModuleId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
