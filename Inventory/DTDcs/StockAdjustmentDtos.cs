// SalesSystem.Application/Features/Inventory/DTDcs/StockAdjustmentDtos.cs
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace SalesSystem.Application.Features.Inventory.DTDcs
{
    public class CreateStockAdjustmentRequest
    {
        [Required]
        public DateTime AdjustmentDate { get; set; } = DateTime.Now;

        [Required]
        [StringLength(50)]
        public string AdjustmentType { get; set; } = string.Empty; // Count, Damage, Theft, Transfer, Return

        [StringLength(500)]
        public string? Reason { get; set; }

        [StringLength(1000)]
        public string? Notes { get; set; }

        [Required]
        public List<StockAdjustmentDetailRequest> AdjustmentDetails { get; set; } = new();
    }

    public class StockAdjustmentDetailRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int PhysicalCount { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class StockAdjustmentDto
    {
        public int AdjustmentId { get; set; }
        public string AdjustmentNumber { get; set; } = string.Empty;
        public DateTime AdjustmentDate { get; set; }
        public string AdjustmentType { get; set; } = string.Empty;
        public string? Reason { get; set; }
        public string Status { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public decimal TotalDifferenceValue { get; set; }
        public List<StockAdjustmentDetailDto> AdjustmentDetails { get; set; } = new();
    }

    public class StockAdjustmentDetailDto
    {
        public int DetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public int SystemCount { get; set; }
        public int PhysicalCount { get; set; }
        public int Difference { get; set; }
        public decimal CostPrice { get; set; }
        public decimal DifferenceValue { get; set; }
        public string? Notes { get; set; }
        public string? BatchNumber { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }

    public class UpdateStockAdjustmentStatusRequest
    {
        [Required]
        public string Status { get; set; } = string.Empty; // Approved, Rejected, Completed

        [StringLength(500)]
        public string? ReviewNotes { get; set; }
    }

    // DTOs للتقارير
    public class StockAdjustmentReportDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalAdjustments { get; set; }
        public decimal TotalGainValue { get; set; }
        public decimal TotalLossValue { get; set; }
        public decimal NetDifferenceValue { get; set; }
        public List<AdjustmentByType> AdjustmentsByType { get; set; } = new();
        public List<AdjustmentByProduct> TopAdjustedProducts { get; set; } = new();
    }

    public class AdjustmentByType
    {
        public string AdjustmentType { get; set; } = string.Empty;
        public int Count { get; set; }
        public decimal TotalValue { get; set; }
    }

    public class AdjustmentByProduct
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int TotalAdjustments { get; set; }
        public decimal TotalDifferenceValue { get; set; }
    }
}