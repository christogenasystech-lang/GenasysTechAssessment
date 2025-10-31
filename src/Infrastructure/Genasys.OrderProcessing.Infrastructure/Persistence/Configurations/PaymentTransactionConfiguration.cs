using Genasys.OrderProcessing.Domain.Entities;
using Genasys.OrderProcessing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Genasys.OrderProcessing.Infrastructure.Persistence.Configurations
{
    public class PaymentTransactionConfiguration : IEntityTypeConfiguration<PaymentTransaction>
    {
        public void Configure(EntityTypeBuilder<PaymentTransaction> builder)
        {
            builder.HasKey(p => p.TransactionId);

            builder.Property(p => p.Amount);

            builder.Property(p => p.Status)
                .IsRequired()
                .HasConversion(new EnumToStringConverter<PaymentStatus>());
        }
    }
}
