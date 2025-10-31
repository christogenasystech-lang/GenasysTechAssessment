namespace Genasys.OrderProcessing.Contracts.Requests
{
    public class CreateOrderRequest
    {
        public string CustomerId { get; set; } = string.Empty;
        public List<CreateOrderItemRequest> Items { get; set; } = new List<CreateOrderItemRequest>();
    }
}
