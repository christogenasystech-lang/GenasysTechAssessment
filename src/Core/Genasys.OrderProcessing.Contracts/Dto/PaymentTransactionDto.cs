namespace Genasys.OrderProcessing.Contracts.Dto
{
    public class PaymentTransactionDto
    {
        public Guid TransactionId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime ProcessedAt { get; set; }
    }
}
