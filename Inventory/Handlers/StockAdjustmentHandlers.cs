// SalesSystem.Application/Features/Inventory/Handlers/StockAdjustmentHandlers.cs
using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Inventory.Commands;
using SalesSystem.Application.Features.Inventory.DTDcs;
using SalesSystem.Application.Features.Inventory.Queries;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities.Inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Inventory.Handlers
{
    // Handler لإنشاء تعديل مخزون
    public class CreateStockAdjustmentCommandHandler : IRequestHandler<CreateStockAdjustmentCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateStockAdjustmentCommandHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<int> Handle(CreateStockAdjustmentCommand request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));
            if (request.Request == null) throw new ArgumentException("Adjustment request payload is required", nameof(request));

            // إنشاء رقم تعديل تلقائي
            var adjustmentNumber = await GenerateAdjustmentNumberAsync(cancellationToken).ConfigureAwait(false);

            var adjustment = new StockAdjustment
            {
                AdjustmentNumber = adjustmentNumber,
                AdjustmentDate = request.Request.AdjustmentDate,
                AdjustmentType = request.Request.AdjustmentType,
                Reason = request.Request.Reason,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            adjustment.AdjustmentDetails = new List<StockAdjustmentDetail>();

            // إضافة التفاصيل
            foreach (var detailRequest in request.Request.AdjustmentDetails ?? Enumerable.Empty<StockAdjustmentDetailRequest>())
            {
                var product = await _context.Products
                   .AsNoTracking()
                   .FirstOrDefaultAsync(p => p.ProductId == detailRequest.ProductId, cancellationToken)
                   .ConfigureAwait(false);

                if (product == null)
                    throw new InvalidOperationException($"Product with ID {detailRequest.ProductId} not found");

                var detail = new StockAdjustmentDetail
                {
                    ProductId = detailRequest.ProductId,
                    SystemCount = product.StockQuantity,
                    PhysicalCount = detailRequest.PhysicalCount,
                    Difference = detailRequest.PhysicalCount - product.StockQuantity,
                    Notes = detailRequest.Notes,
                    BatchNumber = detailRequest.BatchNumber,
                    ExpiryDate = detailRequest.ExpiryDate
                };

                adjustment.AdjustmentDetails.Add(detail);
            }

            _context.StockAdjustments.Add(adjustment);
            await _context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

            return adjustment.AdjustmentId;
        }

        private async Task<string> GenerateAdjustmentNumberAsync(CancellationToken cancellationToken)
        {
            var today = DateTime.Today;
            var nextDay = today.AddDays(1);

            var lastAdjustment = await _context.StockAdjustments
                .AsNoTracking()
                .Where(a => a.AdjustmentDate >= today && a.AdjustmentDate < nextDay)
                .OrderByDescending(a => a.AdjustmentId)
                .FirstOrDefaultAsync(cancellationToken)
                .ConfigureAwait(false);

            int sequence = 1;
            if (lastAdjustment != null && !string.IsNullOrWhiteSpace(lastAdjustment.AdjustmentNumber))
            {
                var parts = lastAdjustment.AdjustmentNumber.Split('-', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 0)
                {
                    var lastPart = parts.Last();
                    if (int.TryParse(lastPart, out var parsed))
                    {
                        sequence = parsed + 1;
                    }
                }
            }

            return $"ADJ-{today:yyyyMMdd}-{sequence:D4}";
        }
    }

    // Handler لجلب تعديلات المخزون (قابل للبحث والـ paging)
    public class GetStockAdjustmentsQueryHandler : IRequestHandler<GetStockAdjustmentsQuery, List<StockAdjustmentDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetStockAdjustmentsQueryHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<StockAdjustmentDto>> Handle(GetStockAdjustmentsQuery request, CancellationToken cancellationToken)
        {
            if (request == null) return new List<StockAdjustmentDto>();

            var query = _context.StockAdjustments
                .Include(a => a.AdjustmentDetails)
                    .ThenInclude(d => d.Product)
                .AsQueryable();

            // التصفية حسب التاريخ
            if (request.StartDate.HasValue)
                query = query.Where(a => a.AdjustmentDate >= request.StartDate.Value);
            if (request.EndDate.HasValue)
                query = query.Where(a => a.AdjustmentDate <= request.EndDate.Value);

            // التصفية حسب النوع
            if (!string.IsNullOrEmpty(request.AdjustmentType))
                query = query.Where(a => a.AdjustmentType == request.AdjustmentType);

            // التصفية حسب الحالة
            if (!string.IsNullOrEmpty(request.Status))
                query = query.Where(a => a.Status == request.Status);

            // إعدادات الـ paging آمنة
            int page = Math.Max(1, request.Page);
            int pageSize = Math.Max(1, request.PageSize);

            var adjustments = await query
                .AsNoTracking()
                .OrderByDescending(a => a.AdjustmentDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            // تحويل إلى DTOs
            var result = adjustments.Select(a => new StockAdjustmentDto
            {
                AdjustmentId = a.AdjustmentId,
                AdjustmentNumber = a.AdjustmentNumber,
                AdjustmentDate = a.AdjustmentDate,
                AdjustmentType = a.AdjustmentType,
                Reason = a.Reason,
                Status = a.Status,
                CreatedAt = a.CreatedAt,
                // مجموع القيم باستخدام تحويل إلى decimal والتعامل مع احتمال وجود Product null
                TotalDifferenceValue = (a.AdjustmentDetails ?? Enumerable.Empty<StockAdjustmentDetail>())
                    .Sum(d => Math.Abs((decimal)d.Difference * (d.Product?.CostPrice ?? 0m))),
                AdjustmentDetails = (a.AdjustmentDetails ?? Enumerable.Empty<StockAdjustmentDetail>())
                    .Select(d => new StockAdjustmentDetailDto
                    {
                        DetailId = d.DetailId,
                        ProductId = d.ProductId,
                        ProductCode = d.Product?.ProductCode,
                        ProductName = d.Product?.ProductName,
                        SystemCount = d.SystemCount,
                        PhysicalCount = d.PhysicalCount,
                        Difference = d.Difference,
                        CostPrice = d.Product?.CostPrice ?? 0m,
                        DifferenceValue = Math.Abs((decimal)d.Difference * (d.Product?.CostPrice ?? 0m)),
                        Notes = d.Notes,
                        BatchNumber = d.BatchNumber,
                        ExpiryDate = d.ExpiryDate
                    }).ToList()
            }).ToList();

            return result;
        }
    }
}
