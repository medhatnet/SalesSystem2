using System;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.DTOs
{
    public class InventoryTransactionDto
    {
        public int TransactionId { get; set; }
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public required string TransactionNumber { get; set; } = string.Empty;
        public TransactionType TransactionType { get; set; }
        public string TransactionTypeName => TransactionType.ToString();
        public int Quantity { get; set; }
        public int StockBefore { get; set; }
        public int StockAfter { get; set; }
        public string? ReferenceType { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class CreateInventoryTransactionRequest
    {
        public int ProductId { get; set; }
        public TransactionType TransactionType { get; set; }
        public int Quantity { get; set; }
        public string? ReferenceType { get; set; }
        public int ReferenceId { get; set; }
        public string? ReferenceNumber { get; set; }
        public string? Notes { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class StockMovementReportDto
    {
        public string? ProductName { get; set; }
        public string? ProductCode { get; set; }
        public int StockIn { get; set; }
        public int StockOut { get; set; }
        public int CurrentStock { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }
}