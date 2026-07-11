using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class InstructorWalletConfiguration : IEntityTypeConfiguration<InstructorWallet>
    {
        public void Configure(EntityTypeBuilder<InstructorWallet> builder)
        {
            builder.HasKey(iw => iw.Id);

            builder.HasIndex(iw => iw.InstructorId)
                .IsUnique(); // One-to-One

            builder.Property(iw => iw.TotalEarnings)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0.00m);

            builder.Property(iw => iw.CurrentBalance)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0.00m);

            builder.Property(iw => iw.PendingBalance)
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0.00m);

            builder.HasOne(iw => iw.Instructor)
                .WithOne(u => u.InstructorWallet)
                .HasForeignKey<InstructorWallet>(iw => iw.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t => t.HasCheckConstraint("CK_Balance_Positive", "[CurrentBalance] >= 0"));
        }
    }
}
