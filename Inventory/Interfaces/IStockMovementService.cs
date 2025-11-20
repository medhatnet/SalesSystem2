using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;
using SalesSystem.Domain.Entities.Purchases;
using SalesSystem.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Inventory.Interfaces
{
    /// <summary>
    /// خدمة توليد حركات المخزون تلقائيًا من مستندات النظام
    /// </summary>
    public interface IStockMovementService
    {
        Task CreateForGoodsReceiptAsync(GoodsReceipt receipt, IEnumerable<GoodsReceiptDetail> details, int createdByUserId);
        Task CreateForSalesInvoiceAsync(Invoice invoice, IEnumerable<InvoiceDetail> details, int warehouseId, int createdByUserId);
        Task CreateForStockAdjustmentAsync(StockAdjustment adjustment, IEnumerable<StockAdjustmentDetail> details, int createdByUserId);

        /// <summary>
        /// إنشاء حركة تحويل بين مخازن (سجل واحد من نوع Transfer أو سجلين Out/ In حسب تصميمك)
        /// </summary>
        Task CreateForTransferAsync(int productId, decimal quantity, int fromWarehouseId, int toWarehouseId,
                                    long sourceDocumentId, string? referenceNumber, int createdByUserId,
                                    bool asTwoMovements = false);
    }
}