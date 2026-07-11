using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class StudentWishlistConfiguration : IEntityTypeConfiguration<StudentWishlist>
    {
        public void Configure(EntityTypeBuilder<StudentWishlist> builder)
        {
            builder.HasKey(sw => sw.Id);

            builder.HasOne(sw => sw.Student)
                .WithMany()
                .HasForeignKey(sw => sw.StudentId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(sw => sw.Course)
                .WithMany()
                .HasForeignKey(sw => sw.CourseId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasIndex(sw => new { sw.StudentId, sw.CourseId }).IsUnique();
        }
    }
}
