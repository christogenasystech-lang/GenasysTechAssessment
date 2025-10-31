using Genasys.OrderProcessing.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Genasys.OrderProcessing.Infrastructure.Persistence
{
    public class OrderProcessingDbContextSeed
    {
        public static async Task SeedSampleDataAsync(OrderProcessingDbContext context, ILogger<OrderProcessingDbContextSeed> logger)
        {
            if (!context.InventoryItems.Any())
            {
                logger.LogInformation("Seeding initial inventory data.");

                await context.InventoryItems.AddRangeAsync(
                    new InventoryItem { ProductId = "PROD-001", AvailableQuantity = 100, ReservedQuantity = 0 },
                    new InventoryItem { ProductId = "PROD-002", AvailableQuantity = 50, ReservedQuantity = 0 },
                    new InventoryItem { ProductId = "PROD-003", AvailableQuantity = 200, ReservedQuantity = 0 },
                    new InventoryItem { ProductId = "PROD-FAIL-TEST", AvailableQuantity = 10, ReservedQuantity = 0 } // For testing
                );

                await context.SaveChangesAsync();
                logger.LogInformation("Finished seeding data.");
            }
        }
    }
}
