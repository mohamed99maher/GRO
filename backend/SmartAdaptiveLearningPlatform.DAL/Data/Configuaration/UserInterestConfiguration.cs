using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class UserInterestConfiguration : IEntityTypeConfiguration<UserInterest>
    {
        public void Configure(EntityTypeBuilder<UserInterest> builder)
        {
            builder.HasKey(ui => new { ui.StudentId, ui.CategoryId }); // Composite Key

            builder.HasOne(ui => ui.Student)
                   .WithMany(u => u.UserInterests)
                   .HasForeignKey(ui => ui.StudentId)
                   .IsRequired() 
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(ui => ui.Category)
                   .WithMany()
                   .HasForeignKey(ui => ui.CategoryId)
                   .IsRequired() 
                   .OnDelete(DeleteBehavior.Cascade);


        }
    }
}
