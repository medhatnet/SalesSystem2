namespace SalesSystem.Application.Features.Inventory.DTOs
{
    public class ReorderItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal CurrentStock { get; set; }
        public decimal ReorderLevel { get; set; }
    }
}