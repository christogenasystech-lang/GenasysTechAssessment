using Genasys.OrderProcessing.Application.Common.Exceptions;
using Genasys.OrderProcessing.Application.Common.Interfaces;
using Genasys.OrderProcessing.Contracts.Dto;
using Genasys.OrderProcessing.Contracts.Requests;
using Genasys.OrderProcessing.Contracts.Responses;
using Genasys.OrderProcessing.Domain.Entities;
using Genasys.OrderProcessing.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Genasys.OrderProcessing.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IApplicationDbContext context, ILogger<PaymentService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<PaymentTransactionDto?> GetPaymentStatusAsync(Guid transactionId)
        {
            var transaction = await _context.PaymentTransactions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.TransactionId == transactionId);

            if (transaction == null)
            {
                return null;
            }

            return new PaymentTransactionDto
            {
                TransactionId = transaction.TransactionId,
                OrderId = transaction.OrderId,
                Amount = transaction.Amount,
                Status = transaction.Status.ToString(),
                ProcessedAt = transaction.ProcessedAt
            };
        }

        public async Task<ProcessPaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request)
        {
            var transaction = new PaymentTransaction
            {
                TransactionId = Guid.NewGuid(),
                OrderId = request.OrderId,
                Amount = request.Amount,
                Status = PaymentStatus.Pending,
                ProcessedAt = DateTime.UtcNow
            };

            await _context.PaymentTransactions.AddAsync(transaction);
            await _context.SaveChangesAsync(CancellationToken.None);

            _logger.LogInformation("Processing payment {TransactionId} for Order {OrderId}", transaction.TransactionId, request.OrderId);

            bool paymentSucceeded = true;

            if (paymentSucceeded)
            {
                transaction.Status = PaymentStatus.Completed;
                _logger.LogInformation("Payment {TransactionId} completed.", transaction.TransactionId);

                await _context.SaveChangesAsync(CancellationToken.None);
                return new ProcessPaymentResponse
                {
                    TransactionId = transaction.TransactionId,
                    Status = transaction.Status.ToString(),
                    Message = "Payment processed successfully."
                };
            }
            else
            {
                transaction.Status = PaymentStatus.Failed;
                _logger.LogWarning("Payment {TransactionId} failed.", transaction.TransactionId);

                await _context.SaveChangesAsync(CancellationToken.None);
                return new ProcessPaymentResponse
                {
                    TransactionId = transaction.TransactionId,
                    Status = transaction.Status.ToString(),
                    Message = "Payment failed. Insufficient funds."
                };
            }
        }
    }
}
