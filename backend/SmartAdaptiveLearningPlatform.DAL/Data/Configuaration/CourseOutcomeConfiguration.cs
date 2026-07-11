using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseOutcomeConfiguration : IEntityTypeConfiguration<CourseOutcome>
    {
        public void Configure(EntityTypeBuilder<CourseOutcome> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(o => o.Course)
                .WithMany(c => c.Outcomes)
                .HasForeignKey(o => o.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
