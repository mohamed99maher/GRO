using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class RoadmapCertificateConfiguration : IEntityTypeConfiguration<RoadmapCertificate>
    {
        public void Configure(EntityTypeBuilder<RoadmapCertificate> builder)
        {
            builder.HasKey(rc => rc.Id);
            builder.Property(rc => rc.Id).ValueGeneratedOnAdd();

            builder.HasIndex(rc => new { rc.StudentId, rc.RoadmapId })
                .IsUnique();

            builder.HasIndex(rc => rc.CertificateCode)
                .IsUnique();

            builder.Property(rc => rc.CertificateCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(rc => rc.CertificateUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(rc => rc.Roadmap)
                .WithMany()
                .HasForeignKey(rc => rc.RoadmapId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
