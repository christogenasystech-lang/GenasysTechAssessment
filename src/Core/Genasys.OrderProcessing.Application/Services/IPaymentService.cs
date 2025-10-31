using Genasys.OrderProcessing.Contracts.Dto;
using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Contracts.Responses;

namespace Genasys.OrderProcessing.Application.Services
{
    public interface IPaymentService
    {
        Task<ProcessPaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request);
        Task<PaymentTransactionDto?> GetPaymentStatusAsync(Guid transactionId);
    }
}
