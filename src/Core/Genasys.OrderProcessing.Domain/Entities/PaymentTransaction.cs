using Genasys.OrderProcessing.Domain.Enums;

namespace Genasys.OrderProcessing.Domain.Entities
{
    public class PaymentTransaction
    {
        public Guid TransactionId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime ProcessedAt { get; set; }
    }
}
