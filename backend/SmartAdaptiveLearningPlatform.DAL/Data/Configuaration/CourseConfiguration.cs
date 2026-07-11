using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.HasKey(c => c.Id);

            builder.Property(c => c.Title)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(c => c.Description)
                .IsRequired()
                .HasMaxLength(500);

            builder.Property(c => c.Price)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0.00m);

            builder.Property(c => c.OriginalPrice)
                .HasColumnType("decimal(18,2)")
                .IsRequired(false);

            builder.Property(c => c.ViewCount)
                .HasDefaultValue(0);

            builder.Property(c => c.AverageRating)
                .HasColumnType("decimal(3,2)")
                .HasDefaultValue(0m);

            builder.ToTable(t => t.HasCheckConstraint("CK_Course_Price_Min", "[Price] >= 0"));

            // Prevent multiple cascade paths
            builder.HasOne(c => c.Instructor)
                .WithMany()
                .HasForeignKey(c => c.InstructorId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(c => c.Category)
                .WithMany(cat => cat.Courses)
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.Property(c => c.Language)
               .HasConversion<string>() 
               .HasMaxLength(20);

            builder.Property(c => c.Level)
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(c => c.ReviewStatus)
                .HasConversion<string>()
                .HasMaxLength(20)
                .HasDefaultValue(CourseReviewStatus.None);

            builder.Property(c => c.Draft)
                .HasDefaultValue(true);

            builder.Property(c => c.IsPublished)
                   .HasDefaultValue(false);

            builder.Property(c => c.PreviewVideoUrl)
                   .HasMaxLength(500)
                   .IsRequired(false);

            builder.Property(c => c.AdminNotes)
                   .HasMaxLength(1000)
                   .IsRequired(false);
        }
    }
}
