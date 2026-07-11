using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartAdaptiveLearningPlatform.DAL 
{
    public class InstructorPaymentMethodConfiguration : IEntityTypeConfiguration<InstructorPaymentMethod>
    {
        public void Configure(EntityTypeBuilder<InstructorPaymentMethod> builder)
        {
            builder.HasOne(p => p.Instructor)
                .WithMany(i => i.PaymentMethods)
                .HasForeignKey(p => p.InstructorId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}
