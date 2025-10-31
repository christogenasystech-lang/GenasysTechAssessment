namespace Genasys.OrderProcessing.Contracts.Requests
{
    public class ProcessPaymentRequest
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
    }
}
