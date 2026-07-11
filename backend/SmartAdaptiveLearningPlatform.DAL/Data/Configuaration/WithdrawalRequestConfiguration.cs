using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SmartAdaptiveLearningPlatform.DAL
{
    public class WithdrawalRequestConfiguration : IEntityTypeConfiguration<WithdrawalRequest>
    {
        public void Configure(EntityTypeBuilder<WithdrawalRequest> builder)
        {
            builder.HasKey(wr => wr.Id);
            builder.Property(wr => wr.Amount)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(wr => wr.PayoutMethod)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(wr => wr.PayoutDetails)
                .IsRequired()
                .HasMaxLength(250);

            builder.Property(wr => wr.Status)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue("Pending");

            builder.Property(wr => wr.AdminNotes)
                .HasMaxLength(500);

            builder.ToTable(t => t.HasCheckConstraint("CK_With_Amount_Positive", "[Amount] > 0"));
        }
    }
}
