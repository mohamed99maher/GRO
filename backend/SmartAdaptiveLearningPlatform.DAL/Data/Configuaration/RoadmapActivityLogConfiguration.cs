using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapActivityLogConfiguration : IEntityTypeConfiguration<RoadmapActivityLog>
    {
        public void Configure(EntityTypeBuilder<RoadmapActivityLog> builder)
        {
            builder.HasKey(ral => ral.Id);
            builder.Property(ral => ral.ActionTaken)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(ral => ral.Reason)
                .HasMaxLength(500);

            builder.HasOne(ral => ral.Roadmap)
                .WithMany()
                .HasForeignKey(ral => ral.RoadmapId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
