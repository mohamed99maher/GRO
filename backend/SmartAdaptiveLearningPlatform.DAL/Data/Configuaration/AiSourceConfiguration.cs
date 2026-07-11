using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class AiSourceConfiguration : IEntityTypeConfiguration<AiSource>
    {
        public void Configure(EntityTypeBuilder<AiSource> builder)
        {
            builder.HasKey(x => x.Id);

            builder.Property(x => x.TopicName)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(x => x.SourceName)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(x => x.SourceUrl)
                .IsRequired()
                .HasMaxLength(2000);

            builder.Property(x => x.SourceType)
                .IsRequired()
                .HasMaxLength(50)
                .HasDefaultValue("Educational");

            builder.Property(x => x.Requests)
                .HasDefaultValue(0);

            builder.Property(x => x.Roadmaps)
                .HasDefaultValue(0);
        }
    }
}
