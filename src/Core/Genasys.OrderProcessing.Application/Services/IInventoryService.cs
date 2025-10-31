using Genasys.OrderProcessing.Contracts.Dto;

namespace Genasys.OrderProcessing.Application.Services
{
    public interface IInventoryService
    {
        Task<InventoryItemDto?> GetProductAvailabilityAsync(string productId);
        Task<bool> ReserveItemsAsync(string productId, int quantity);
        Task<bool> ReleaseItemsAsync(string productId, int quantity);
    }
}
