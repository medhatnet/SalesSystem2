using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Application.Features.Inventory.DTOs;
using SalesSystem.Domain.Entities.Sales;

namespace SalesSystem.Application.Features.Inventory.Interfaces
{
    /// <summary>
    /// واجهة خدمات المخزون على مستوى التطبيق
    /// </summary>
    public interface IInventoryService
    {
        Task<decimal> GetStockOnHandAsync(int productId, int warehouseId, CancellationToken ct = default);
        Task<List<ProductStockDto>> GetProductStocksAsync(int productId, CancellationToken ct = default);
        Task<bool> ValidateStockAvailabilityAsync(int productId, decimal requiredQty, CancellationToken ct = default);
        /// <summary>
        /// تسوية مخزون (زيادة/نقص) وتسجيل حركة Adjustment
        /// </summary>
        Task AdjustStockAsync(int productId, int warehouseId, decimal quantityDelta, decimal unitCost,
                              string? note, int userId, CancellationToken ct = default);

        /// <summary>
        /// تحويل كمية بين مخزنين وتسجيل حركات (خروج + دخول)
        /// </summary>
        Task TransferStockAsync(int productId, int fromWarehouseId, int toWarehouseId, decimal quantity,
                                decimal unitCost, string? reference, int userId, CancellationToken ct = default);

        /// <summary>
        /// كارت صنف (حركات خلال فترة؛ يمكن التصفية بمخزن معيّن)
        /// </summary>
        Task<List<StockCardEntryDto>> GetStockCardAsync(int productId, DateTime from, DateTime to,
                                                        int? warehouseId = null, CancellationToken ct = default);

        /// <summary>
        /// قائمة الأصناف التي تحتاج إعادة الطلب
        /// </summary>
        Task<List<ReorderItemDto>> GetReorderListAsync(CancellationToken ct = default);
        Task<bool> ValidateStockAvailabilityAsync(object productId, object quantity);
        Task CreateSaleTransactionFromInvoiceAsync(InvoiceDetail detail, string invoiceNumber, string createdBy);
    }
}