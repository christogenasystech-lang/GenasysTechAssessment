using Genasys.OrderProcessing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Genasys.OrderProcessing.Infrastructure.Persistence.Configurations
{
    public class InventoryItemConfiguration : IEntityTypeConfiguration<InventoryItem>
    {
        public void Configure(EntityTypeBuilder<InventoryItem> builder)
        {
            builder.HasKey(i => i.ProductId);

            builder.Property(i => i.ProductId)
                .HasMaxLength(50);

            builder.Property(i => i.RowVersion)
                .IsRowVersion();
        }
    }
}
