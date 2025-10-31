using Genasys.OrderProcessing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Genasys.OrderProcessing.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Order> Orders { get; }
        DbSet<OrderItem> OrderItems { get; }
        DbSet<InventoryItem> InventoryItems { get; }
        DbSet<PaymentTransaction> PaymentTransactions { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
