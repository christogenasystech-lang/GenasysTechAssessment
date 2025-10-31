using Genasys.OrderProcessing.Domain.Entities;
using Genasys.OrderProcessing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Genasys.OrderProcessing.Infrastructure.Persistence.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            builder.Property(o => o.CustomerId)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(o => o.TotalAmount);

            builder.Property(o => o.Status)
                .IsRequired()
                .HasConversion(new EnumToStringConverter<OrderStatus>());

            builder.HasMany(o => o.Items)
                .WithOne(oi => oi.Order)
                .HasForeignKey(oi => oi.OrderId);
        }
    }
}
