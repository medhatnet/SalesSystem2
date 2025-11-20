using MediatR;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;
using SalesSystem.Domain.Entities.Purchases;
using SalesSystem.Domain.Entities.Sales;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Inventory.Events
{
    public record GoodsReceiptPostedNotification(GoodsReceipt Receipt, IEnumerable<GoodsReceiptDetail> Details, int UserId) : INotification;
    public record SalesInvoicePostedNotification(Invoice Invoice, IEnumerable<InvoiceDetail> Details, int WarehouseId, int UserId) : INotification;
    public record StockAdjustmentAppliedNotification(StockAdjustment Adjustment, IEnumerable<StockAdjustmentDetail> Details, int UserId) : INotification;
}