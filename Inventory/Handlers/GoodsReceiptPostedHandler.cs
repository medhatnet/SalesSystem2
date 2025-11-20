using MediatR;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Features.Inventory.Interfaces;
using SalesSystem.Application.Features.Inventory.Notifications;

namespace SalesSystem.Application.Features.Inventory.Handlers
{
    public class GoodsReceiptPostedHandler : INotificationHandler<GoodsReceiptPostedNotification>
    {
        private readonly IStockMovementService _svc;

        public GoodsReceiptPostedHandler(IStockMovementService svc)
        {
            _svc = svc;
        }

        public async Task Handle(GoodsReceiptPostedNotification n, CancellationToken ct)
        {
            await _svc.CreateForGoodsReceiptAsync(n.Receipt, n.Details, n.UserId);
        }
    }

    public class SalesInvoicePostedHandler : INotificationHandler<SalesInvoicePostedNotification>
    {
        private readonly IStockMovementService _svc;

        public SalesInvoicePostedHandler(IStockMovementService svc)
        {
            _svc = svc;
        }

        public async Task Handle(SalesInvoicePostedNotification n, CancellationToken ct)
        {
            await _svc.CreateForSalesInvoiceAsync(n.Invoice, n.Details, n.WarehouseId, n.UserId);
        }
    }

    public class StockAdjustmentAppliedHandler : INotificationHandler<StockAdjustmentAppliedNotification>
    {
        private readonly IStockMovementService _svc;

        public StockAdjustmentAppliedHandler(IStockMovementService svc)
        {
            _svc = svc;
        }

        public async Task Handle(StockAdjustmentAppliedNotification n, CancellationToken ct)
        {
            await _svc.CreateForStockAdjustmentAsync(n.Adjustment, n.Details, n.UserId);
        }
    }
}
