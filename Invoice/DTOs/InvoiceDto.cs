using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Invoices.DTOs
{
    public class InvoiceDto
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public int? CustomerId { get; set; }
        public string? CustomerName { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
        public int Id { get; internal set; }
        public int UserId { get; internal set; }
        public string? UserName { get; internal set; }
        public decimal SubTotal { get; internal set; }
        public decimal TaxAmount { get; internal set; }
        public decimal PaymentMethod { get; internal set; }
        public string? Status { get; internal set; }
        public string? Notes { get; internal set; }
        public DateTime CreatedAt { get; internal set; }
        public DateTime UpdatedAt { get; internal set; }
        public string? InvoiceItems { get; internal set; }
        public decimal Total { get; internal set; }
        public DateTime Date { get; internal set; }
    }

    public class InvoiceDetailDto : InvoiceDto
    {
        public List<InvoiceItemDto> Items { get; set; } = new List<InvoiceItemDto>();
        public decimal PaidAmount { get; set; }
        public decimal RemainingAmount { get; set; }
        public int ProductId { get; internal set; }
        public string ProductName { get; internal set; }
        public int Quantity { get; internal set; }
        public decimal TotalPrice { get; internal set; }
    }

    public class InvoiceItemDto
    {
        public int DetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string ProductCode { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal TotalPrice { get; set; }
        public object Id { get; internal set; }
        public object Notes { get; internal set; }
    }

    public class CreateInvoiceRequest
    {
        public int? CustomerId { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public List<CreateInvoiceItemRequest> Items { get; set; } = new List<CreateInvoiceItemRequest>();
    }

    public class CreateInvoiceItemRequest
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; } = 0;
    }
}