using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SalesSystem.Application.Features.Inventory.Interfaces;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;
using SalesSystem.Domain.Entities.Purchases;
using SalesSystem.Domain.Entities.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalesSystem.Infrastructure.Features.Inventory.Services
{
    /// <summary>
    /// خدمة توليد حركات المخزون تلقائيًا
    /// </summary>
    public class StockMovementService : IStockMovementService
    {
        private readonly IApplicationDbContext _db;

        public StockMovementService(IApplicationDbContext db)
        {
            _db = db;
        }

        #region Goods Receipt (In)
        public async Task CreateForGoodsReceiptAsync(GoodsReceipt receipt, IEnumerable<GoodsReceiptDetail> details, int createdByUserId)
        {
            if (receipt == null) throw new ArgumentNullException(nameof(receipt));
            if (details == null) throw new ArgumentNullException(nameof(details));
            if (!details.Any()) return;

            await using var tx = await _db.BeginTransactionAsync();
            try
            {
                var movements = new List<StockMovement>();

                foreach (var d in details)
                {
                    var unitCost = d.UnitCost; // تكلفة شراء من السطر
                    var qty = d.ReceivedQuantity;

                    var movement = new StockMovement
                    {
                        ProductId = d.ProductId,
                        MovementDate = receipt.ReceiptDate.ToUniversalTime(),
                        StockMovementType = StockMovementType.In,
                        Quantity = qty,
                        UnitCost = unitCost,
                        TotalCost = qty * unitCost,
                        WarehouseId = (int)receipt.WarehouseId,
                        SourceDocumentType = StockSourceDocumentType.GoodsReceipt,
                        SourceDocumentId = d.Id,
                        ReferenceNumber = receipt.ReceiptNumber,
                        Notes = "استلام مشتريات",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    movements.Add(movement);

                    // تحديث رصيد المخزن للمنتج
                    await UpsertProductStockAsync(d.ProductId, receipt.WarehouseId, qty, isIncrease: true);
                }

                _db.StockMovements.AddRange(movements);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        private async Task<object> UpsertProductStockAsync(int productId, int? warehouseId, int qty, bool isIncrease)
        {
            // TODO: implement logic
            return default;
        }
        #endregion

        #region Sales Invoice (Out)
        public async Task CreateForSalesInvoiceAsync(Invoice invoice, IEnumerable<InvoiceDetail> details, int warehouseId, int createdByUserId)
        {
            if (invoice == null) throw new ArgumentNullException(nameof(invoice));
            if (details == null) throw new ArgumentNullException(nameof(details));
            if (!details.Any()) return;

            await using var tx = await _db.BeginTransactionAsync();
            try
            {
                var productIds = details.Select(x => x.ProductId).Distinct().ToList();
                var products = await _db.Products 
                    .Where(p => productIds.Contains(p.Id))
                    .Select(p => new { p.Id, p.AverageCost, p.LastPurchaseCost })
                    .AsNoTracking().ToListAsync();

                var movements = new List<StockMovement>();

                foreach (var d in details)
                {
                    var product = products.FirstOrDefault(p => p.Id == d.ProductId);

                    // تكلفة الخروج (Cost) وليست سعر البيع
                    var unitCost =
                        (product?.AverageCost ?? 0m) > 0m ? product!.AverageCost :
                        (product?.LastPurchaseCost ?? 0m) > 0m ? product!.LastPurchaseCost :
                        d.UnitPrice * 0.7m; // Fallback conservative (مثلاً 70% من سعر البيع)

                    var qty = d.Quantity;

                    var movement = new StockMovement
                    {
                        ProductId = d.ProductId,
                        MovementDate = invoice.InvoiceDate.ToUniversalTime(),
                        StockMovementType = StockMovementType.Out,
                        Quantity = qty,
                        UnitCost = unitCost,
                        TotalCost = qty * unitCost,
                        WarehouseId = warehouseId,
                        SourceDocumentType = StockSourceDocumentType.SalesInvoice,
                        SourceDocumentId = d.Id,
                        ReferenceNumber = invoice.InvoiceNumber,
                        Notes = "صرف مبيعات",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    movements.Add(movement);

                    // خصم من رصيد المخزن
                    //await UpsertProductStockAsync(d.ProductId, warehouseId, qty, isIncrease: false);


                }

                _db.StockMovements.AddRange(movements);
                await _db.SaveChangesAsync();

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        #endregion

        #region Stock Adjustment (Adjustment)
        public async Task CreateForStockAdjustmentAsync(StockAdjustment adjustment, IEnumerable<StockAdjustmentDetail> details, int createdByUserId)
        {
            if (adjustment == null) throw new ArgumentNullException(nameof(adjustment));
            if (details == null) throw new ArgumentNullException(nameof(details));
            if (!details.Any()) return;

            await using var tx = await _db.BeginTransactionAsync();
            try
            {
                var movements = new List<StockMovement>();

                foreach (var d in details)
                {
                    // الفرق بين الكمية الفعلية والمتوقعة
                    var delta = d.CountedQuantity - d.BookQuantity;
                    if (delta == 0) continue;

                    var unitCost = d.EstimatedUnitCost; // تقدير التكلفة للحركة

                    var movement = new StockMovement
                    {
                        ProductId = d.ProductId,
                        MovementDate = adjustment.AdjustmentDate.ToUniversalTime(),
                        StockMovementType = StockMovementType.Adjustment,
                        Quantity = Math.Abs(delta),
                        UnitCost = unitCost,
                        TotalCost = Math.Abs(delta) * unitCost,
                        WarehouseId = adjustment.WarehouseId,
                        SourceDocumentType = StockSourceDocumentType.StockAdjustment,
                        SourceDocumentId = d.Id,
                        ReferenceNumber = adjustment.AdjustmentNumber,
                        Notes = delta > 0 ? "زيادة جرد" : "نقص جرد",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    movements.Add(movement);

                    // تحديث الرصيد حسب إشارة الفرق
                    //await UpsertProductStockAsync(d.ProductId, adjustment.WarehouseId, Math.Abs(delta), isIncrease: delta > 0);
                }

                if (movements.Count > 0)
                {
                    _db.StockMovements.AddRange(movements);
                    await _db.SaveChangesAsync();
                }

                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        #endregion

        #region Transfer
        public async Task CreateForTransferAsync(int productId, decimal quantity, int fromWarehouseId, int toWarehouseId,
                                                 long sourceDocumentId, string? referenceNumber, int createdByUserId,
                                                 bool asTwoMovements = false)
        {
            if (quantity <= 0) throw new ArgumentOutOfRangeException(nameof(quantity));
            if (fromWarehouseId == toWarehouseId) throw new ArgumentException("مخزن المصدر والهدف لا يجب أن يكونا نفس المخزن.");

            await using var tx = await _db.BeginTransactionAsync();
            try
            {
                // تكلفة التحويل: استخدم متوسط تكلفة المنتج (إن وجد)
                var product = await _db.Products
                    .Where(p => p.Id == productId)
                    .Select(p => new { p.AverageCost, p.LastPurchaseCost })
                    .AsNoTracking().FirstOrDefaultAsync();

                var unitCost =
                    (product?.AverageCost ?? 0m) > 0m ? product!.AverageCost :
                    (product?.LastPurchaseCost ?? 0m) > 0m ? product!.LastPurchaseCost :
                    0m;

                if (asTwoMovements)
                {
                    // سجلين: Out من المصدر + In إلى الهدف
                    var outMovement = new StockMovement
                    {
                        ProductId = productId,
                        MovementDate = DateTime.UtcNow,
                        StockMovementType = StockMovementType.Out,
                        Quantity = quantity,
                        UnitCost = unitCost,
                        TotalCost = quantity * unitCost,
                        WarehouseId = fromWarehouseId,
                        SourceDocumentType = StockSourceDocumentType.TransferOrder,
                        SourceDocumentId = sourceDocumentId,
                        ReferenceNumber = referenceNumber,
                        Notes = "تحويل مخزون (خروج)",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    var inMovement = new StockMovement
                    {
                        ProductId = productId,
                        MovementDate = DateTime.UtcNow,
                        StockMovementType = StockMovementType.In,
                        Quantity = quantity,
                        UnitCost = unitCost,
                        TotalCost = quantity * unitCost,
                        WarehouseId = toWarehouseId,
                        SourceDocumentType = StockSourceDocumentType.TransferOrder,
                        SourceDocumentId = sourceDocumentId,
                        ReferenceNumber = referenceNumber,
                        Notes = "تحويل مخزون (دخول)",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _db.StockMovements.AddRange(new[] { outMovement, inMovement });
                }
                else
                {
                    // سجل واحد من نوع Transfer (كما في تصميم الكيان)
                    var movement = new StockMovement
                    {
                        ProductId = productId,
                        MovementDate = DateTime.UtcNow,
                        StockMovementType = StockMovementType.Transfer,
                        Quantity = quantity,
                        UnitCost = unitCost,
                        TotalCost = quantity * unitCost,
                        WarehouseId = fromWarehouseId,
                        ToWarehouseId = toWarehouseId,
                        SourceDocumentType = StockSourceDocumentType.TransferOrder,
                        SourceDocumentId = sourceDocumentId,
                        ReferenceNumber = referenceNumber,
                        Notes = "تحويل مخزون",
                        CreatedByUserId = createdByUserId,
                        CreatedAt = DateTime.UtcNow
                    };

                    _db.StockMovements.Add(movement);
                }

                // تحديث أرصدة المخازن
                await UpsertProductStockAsync(productId, fromWarehouseId, quantity, isIncrease: false);
                await UpsertProductStockAsync(productId, toWarehouseId, quantity, isIncrease: true);

                await _db.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }
        #endregion

        #region Helpers

        /// <summary>
        /// تحديث أو إنشاء رصيد المنتج بالمخزن
        /// </summary>
        private async Task UpsertProductStockAsync(int productId, int warehouseId, decimal quantity, bool isIncrease)
        {
            var stock = await _db.ProductStocks
                .AsNoTracking().FirstOrDefaultAsync(s => s.ProductId == productId && s.WarehouseId == warehouseId);

            if (stock == null)
            {
                stock = new ProductStock
                {
                    ProductId = productId,
                    WarehouseId = warehouseId,
                    QuantityOnHand = 0m
                };
                _db.ProductStocks.Add(stock);
            }

            stock.QuantityOnHand = isIncrease
                ? stock.QuantityOnHand + quantity
                : stock.QuantityOnHand - quantity;

            if (stock.QuantityOnHand < 0)
            {
                // يمكنك اختيار رمي استثناء أو السماح بالسالب
                // throw new InvalidOperationException("لا يوجد رصيد كافٍ في المخزن.");
                stock.QuantityOnHand = 0m; // حماية اختيارية
            }
        }

        #endregion
    }
}