using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseCertificateConfiguration : IEntityTypeConfiguration<CourseCertificate>
    {
        public void Configure(EntityTypeBuilder<CourseCertificate> builder)
        {
            // builder.HasKey(cc => new { cc.StudentId, cc.CourseId }); // Composite Key

            builder.HasKey(cc => cc.Id);
            builder.Property(cc => cc.Id)
                .ValueGeneratedOnAdd();

            // 3️⃣ Clever alternative to Composite Key: create Unique Index to prevent duplicates
            // This prevents the same student from getting multiple certificates for the same course
            builder.HasIndex(cc => new { cc.StudentId, cc.CourseId })
                .IsUnique();

            // 4️⃣ Unique Index for certificate code (as before)
            builder.HasIndex(cc => cc.CertificateCode)
                .IsUnique();

            builder.Property(cc => cc.CertificateCode)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(cc => cc.CertificateUrl)
                .IsRequired()
                .HasMaxLength(500);
        }
    }
}
