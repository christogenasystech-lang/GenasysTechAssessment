using Genasys.OrderProcessing.Contracts.Common;
using Genasys.OrderProcessing.Contracts.Dto;
using Genasys.OrderProcessing.Contracts.Requests;

namespace Genasys.OrderProcessing.Application.Services
{
    public interface IOrderService
    {
        Task<OrderDto> CreateOrderAsync(CreateOrderRequest request);
        Task<OrderDto?> GetOrderByIdAsync(Guid id);
        Task<PagedResult<OrderDto>> GetOrdersAsync(int pageNumber, int pageSize);
        Task<OrderDto?> UpdateOrderStatusAsync(Guid id, UpdateOrderStatusRequest request);
    }
}
