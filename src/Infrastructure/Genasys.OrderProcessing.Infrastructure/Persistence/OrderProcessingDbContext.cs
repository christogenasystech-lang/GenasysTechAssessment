using Genasys.OrderProcessing.Application.Common.Interfaces;
using Genasys.OrderProcessing.Domain.Entities;
using Genasys.OrderProcessing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Genasys.OrderProcessing.Infrastructure.Persistence
{
    public class OrderProcessingDbContext : DbContext, IApplicationDbContext
    {
        public OrderProcessingDbContext(DbContextOptions<OrderProcessingDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();
        public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
        public DbSet<PaymentTransaction> PaymentTransactions => Set<PaymentTransaction>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
