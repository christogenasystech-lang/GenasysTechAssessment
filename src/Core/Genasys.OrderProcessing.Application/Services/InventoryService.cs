using Genasys.OrderProcessing.Application.Common.Exceptions;
using Genasys.OrderProcessing.Application.Common.Interfaces;
using Genasys.OrderProcessing.Contracts.Dto;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace Genasys.OrderProcessing.Application.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<InventoryService> _logger;

        private static readonly ConcurrentDictionary<string, SemaphoreSlim> _productLocks = new();

        public InventoryService(IApplicationDbContext context, ILogger<InventoryService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<InventoryItemDto?> GetProductAvailabilityAsync(string productId)
        {
            var item = await _context.InventoryItems
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.ProductId == productId);

            if (item == null)
            {
                return null;
            }

            return new InventoryItemDto
            {
                ProductId = item.ProductId,
                AvailableQuantity = item.AvailableQuantity,
                ReservedQuantity = item.ReservedQuantity
            };
        }

        public async Task<bool> ReserveItemsAsync(string productId, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity to reserve must be positive.", nameof(quantity));
            }

            var semaphore = _productLocks.GetOrAdd(productId, _ => new SemaphoreSlim(1, 1));

            await semaphore.WaitAsync();
            try
            {
                var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

                if (item == null)
                {
                    _logger.LogWarning("ReserveItems: Product {ProductId} not found.", productId);
                    return false;
                }

                if (item.AvailableQuantity < quantity)
                {
                    _logger.LogWarning("ReserveItems: Insufficient stock for {ProductId}. Requested: {Quantity}, Available: {Available}",
                        productId, quantity, item.AvailableQuantity);
                    return false;
                }

                item.AvailableQuantity -= quantity;
                item.ReservedQuantity += quantity;

                await _context.SaveChangesAsync(CancellationToken.None);

                _logger.LogInformation("ReserveItems: Successfully reserved {Quantity} of {ProductId}. New Available: {Available}",
                    quantity, productId, item.AvailableQuantity);

                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency error while reserving stock for {ProductId}.", productId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reserving stock for {ProductId}.", productId);
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }

        public async Task<bool> ReleaseItemsAsync(string productId, int quantity)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity to release must be positive.", nameof(quantity));
            }

            var semaphore = _productLocks.GetOrAdd(productId, _ => new SemaphoreSlim(1, 1));

            await semaphore.WaitAsync();
            try
            {
                var item = await _context.InventoryItems.FirstOrDefaultAsync(i => i.ProductId == productId);

                if (item == null)
                {
                    _logger.LogWarning("ReleaseItems: Product {ProductId} not found.", productId);
                    return false;
                }

                if (item.ReservedQuantity < quantity)
                {
                    _logger.LogWarning("ReleaseItems: Cannot release more than reserved for {ProductId}. Requested: {Quantity}, Reserved: {Reserved}",
                        productId, quantity, item.ReservedQuantity);

                    item.AvailableQuantity += item.ReservedQuantity;
                    item.ReservedQuantity = 0;
                }
                else
                {
                    item.AvailableQuantity += quantity;
                    item.ReservedQuantity -= quantity;
                }

                await _context.SaveChangesAsync(CancellationToken.None);

                _logger.LogInformation("ReleaseItems: Successfully released {Quantity} of {ProductId}. New Available: {Available}",
                    quantity, productId, item.AvailableQuantity);

                return true;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                _logger.LogError(ex, "Concurrency error while releasing stock for {ProductId}.", productId);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error releasing stock for {ProductId}.", productId);
                return false;
            }
            finally
            {
                semaphore.Release();
            }
        }
    }
}
