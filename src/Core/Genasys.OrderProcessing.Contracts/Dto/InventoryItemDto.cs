namespace Genasys.OrderProcessing.Contracts.Dto
{
    public class InventoryItemDto
    {
        public string ProductId { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int ReservedQuantity { get; set; }
    }
}
