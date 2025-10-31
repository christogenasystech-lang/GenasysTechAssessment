using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Contracts.Responses;

namespace Genasys.OrderProcessing.Application.Common.Interfaces
{
    public interface IOrderProcessingClient
    {
        Task<bool> ReserveInventoryAsync(string productId, int quantity);
        Task<bool> ReleaseInventoryAsync(string productId, int quantity);
        Task<ProcessPaymentResponse?> ProcessPaymentAsync(ProcessPaymentRequest request);
    }
}
