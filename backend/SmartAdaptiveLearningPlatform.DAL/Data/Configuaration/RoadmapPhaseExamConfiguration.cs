using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapPhaseExamConfiguration : IEntityTypeConfiguration<RoadmapPhaseExam>
    {
        public void Configure(EntityTypeBuilder<RoadmapPhaseExam> builder)
        {
            builder.HasKey(e => e.Id);
            builder.Property(e => e.Id).ValueGeneratedOnAdd();

            builder.Property(e => e.ExamType)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(e => e.BatchId)
                .IsRequired();

            builder.Property(e => e.TopicKeywordsJson)
                .HasMaxLength(2000);

            builder.HasOne(e => e.Roadmap)
                .WithMany()
                .HasForeignKey(e => e.RoadmapId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(e => e.Course)
                .WithMany()
                .HasForeignKey(e => e.CourseId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
