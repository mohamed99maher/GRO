using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentRoadmapConfiguration : IEntityTypeConfiguration<StudentRoadmap>
    {
        public void Configure(EntityTypeBuilder<StudentRoadmap> builder)
        {
            builder.HasKey(sr => sr.Id);
            builder.Property(sr => sr.Title)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(sr => sr.RoadmapStepsJson)
                .IsRequired()
                .HasDefaultValue("[]");

            builder.Property(sr => sr.IsCompleted)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(sr => sr.IsArchived)
                .IsRequired()
                .HasDefaultValue(false);
        }
    }
}
