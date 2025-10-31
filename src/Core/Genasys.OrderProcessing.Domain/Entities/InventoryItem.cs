namespace Genasys.OrderProcessing.Domain.Entities
{
    public class InventoryItem
    {
        public string ProductId { get; set; } = string.Empty;
        public int AvailableQuantity { get; set; }
        public int ReservedQuantity { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}
