namespace SalesSystem.Application.Features.Inventory.DTOs
{
    public class ProductStockDto
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; } = string.Empty;
        public decimal QuantityOnHand { get; set; }
    }
}