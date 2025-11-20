// SalesSystem.Application/Features/Inventory/Queries/StockAdjustmentQueries.cs
using MediatR;
using SalesSystem.Application.Features.Inventory.DTDcs;
using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Inventory.Queries
{
    public class GetStockAdjustmentsQuery : IRequest<List<StockAdjustmentDto>>
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? AdjustmentType { get; set; }
        public string? Status { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class GetStockAdjustmentByIdQuery : IRequest<StockAdjustmentDto>
    {
        public int AdjustmentId { get; set; }
    }

    public class GetStockAdjustmentReportQuery : IRequest<StockAdjustmentReportDto>
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}