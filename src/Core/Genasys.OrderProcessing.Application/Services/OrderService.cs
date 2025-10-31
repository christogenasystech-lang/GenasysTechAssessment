using Genasys.OrderProcessing.Application.Common.Exceptions;
using Genasys.OrderProcessing.Application.Common.Interfaces;
using Genasys.OrderProcessing.Contracts.Common;
using Genasys.OrderProcessing.Contracts.Dto;
using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Domain.Entities;
using Genasys.OrderProcessing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Genasys.OrderProcessing.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IApplicationDbContext _context;
        private readonly IOrderProcessingClient _client;
        private readonly ILogger<OrderService> _logger;
        private readonly IMemoryCache _cache;
        private const string OrderCachePrefix = "Order_";

        public OrderService(
            IApplicationDbContext context,
            IOrderProcessingClient client,
            ILogger<OrderService> logger,
            IMemoryCache cache)
        {
            _context = context;
            _client = client;
            _logger = logger;
            _cache = cache;
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request)
        {
            _logger.LogInformation("Creating new order for Customer {CustomerId}", request.CustomerId);

            var order = new Order
            {
                Id = Guid.NewGuid(),
                CustomerId = request.CustomerId,
                Status = OrderStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                TotalAmount = request.Items.Sum(i => i.UnitPrice * i.Quantity),
                Items = request.Items.Select(i => new OrderItem
                {
                    Id = Guid.NewGuid(),
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice
                }).ToList()
            };

            var reservedItems = new List<OrderItem>();
            bool allItemsReserved = true;

            foreach (var item in order.Items)
            {
                bool reserved = await _client.ReserveInventoryAsync(item.ProductId, item.Quantity);
                if (reserved)
                {
                    reservedItems.Add(item);
                }
                else
                {
                    _logger.LogWarning("Failed to reserve {Quantity} of {ProductId} for Order {OrderId}",
                        item.Quantity, item.ProductId, order.Id);
                    allItemsReserved = false;
                    break;
                }
            }

            if (!allItemsReserved)
            {
                await RollbackInventoryReservation(reservedItems);
                throw new Exception("Insufficient inventory for one or more items.");
            }

            await _context.Orders.AddAsync(order);
            await _context.SaveChangesAsync(CancellationToken.None);
            _logger.LogInformation("Order {OrderId} created with Pending status. Proceeding to payment.", order.Id);

            var paymentResponse = await _client.ProcessPaymentAsync(new ProcessPaymentRequest
            {
                OrderId = order.Id,
                Amount = order.TotalAmount
            });

            if (paymentResponse?.Status == PaymentStatus.Completed.ToString())
            {
                //Confirm order if payment successful
                order.Status = OrderStatus.Confirmed;
                order.UpdatedAt = DateTime.UtcNow;
                _logger.LogInformation("Payment successful. Order {OrderId} confirmed.", order.Id);
            }
            else
            {
                //Release inventory if payment fails
                _logger.LogWarning("Payment failed for Order {OrderId}. Releasing inventory.", order.Id);
                await RollbackInventoryReservation(order.Items);
                order.Status = OrderStatus.Cancelled;
                order.UpdatedAt = DateTime.UtcNow;
            }

            await _context.SaveChangesAsync(CancellationToken.None);

            return MapOrderToDto(order);
        }

        private async Task RollbackInventoryReservation(List<OrderItem> items)
        {
            _logger.LogInformation("Rolling back inventory for {ItemCount} items.", items.Count);
            foreach (var item in items)
            {
                await _client.ReleaseInventoryAsync(item.ProductId, item.Quantity);
            }
        }

        public async Task<OrderDto?> GetOrderByIdAsync(Guid id)
        {
            string cacheKey = $"{OrderCachePrefix}{id}";
            if (_cache.TryGetValue(cacheKey, out OrderDto? cachedOrder))
            {
                _logger.LogInformation("Cache hit for Order {OrderId}", id);
                return cachedOrder;
            }

            _logger.LogInformation("Cache miss for Order {OrderId}", id);
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return null;
            }

            var orderDto = MapOrderToDto(order);

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetSlidingExpiration(TimeSpan.FromMinutes(5));

            _cache.Set(cacheKey, orderDto, cacheOptions);

            return orderDto;
        }

        public async Task<PagedResult<OrderDto>> GetOrdersAsync(int pageNumber, int pageSize)
        {
            var query = _context.Orders
                .AsNoTracking()
                .Include(o => o.Items)
                .OrderByDescending(o => o.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var dtos = items.Select(MapOrderToDto).ToList();

            return new PagedResult<OrderDto>(dtos, totalCount, pageNumber, pageSize);
        }

        public async Task<OrderDto?> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusRequest request)
        {
            var order = await _context.Orders
                .Include(o => o.Items)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null)
            {
                return null;
            }

            if (!Enum.TryParse<OrderStatus>(request.Status, true, out var newStatus))
            {
                throw new ValidationException("Invalid order status provided.");
            }

            if (order.Status == OrderStatus.Confirmed && newStatus == OrderStatus.Cancelled)
            {
                _logger.LogInformation("Cancelling confirmed Order {OrderId}. Releasing inventory.", order.Id);
                await RollbackInventoryReservation(order.Items);
            }

            order.Status = newStatus;
            order.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(CancellationToken.None);

            _cache.Remove($"{OrderCachePrefix}{id}");

            _logger.LogInformation("Updated status for Order {OrderId} to {Status}", id, newStatus);

            return MapOrderToDto(order);
        }

        private static OrderDto MapOrderToDto(Order order)
        {
            return new OrderDto
            {
                Id = order.Id,
                CustomerId = order.CustomerId,
                Status = order.Status.ToString(),
                TotalAmount = order.TotalAmount,
                CreatedAt = order.CreatedAt,
                UpdatedAt = order.UpdatedAt,
                Items = order.Items.Select(oi => new OrderItemDto
                {
                    ProductId = oi.ProductId,
                    Quantity = oi.Quantity,
                    UnitPrice = oi.UnitPrice
                }).ToList()
            };
        }
    }
}
