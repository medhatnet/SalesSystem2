using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SalesSystem.Application.Interfaces;
using SalesSystem.Application.Features.Inventory.Interfaces;
using SalesSystem.Domain.Entities.Sales;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SalesSystem.Domain.Enums;

namespace SalesSystem.Application.Features.Inventory.Handlers
{
    public class CreateInvoiceCommandHandler
    {
        private readonly IApplicationDbContext _context;
        private readonly IInventoryService _inventoryService;          // لو تستخدم InventoryService
        private readonly IStockMovementService _stockMovementService;  // لو تستخدم StockMovementService (المفضّل)

        public CreateInvoiceCommandHandler(
            IApplicationDbContext context,
            IInventoryService inventoryService,
            IStockMovementService stockMovementService)
        {
            _context = context;
            _inventoryService = inventoryService;
            _stockMovementService = stockMovementService;
        }

        public async Task<int> Handle(CreateInvoiceCommand request, InvoicePaymentStatus invoicePaymentStatus, string pending, CancellationToken cancellationToken)
        {
            // ✅ ابدأ معاملة صحيحة
            await using var transaction = await _context.BeginTransactionAsync();

            try
            {
                // 1) التحقق من توفر المخزون لكل صنف
                foreach (var item in request.Items)
                {
                    // تأكد من أن ValidateStockAvailabilityAsync تستقبل ProductId والكمية المطلوبة
                    var isAvailable = await _inventoryService.ValidateStockAvailabilityAsync(item.ProductId, item.Quantity, cancellationToken);
                    if (!isAvailable)
                        throw new InvalidOperationException($"لا يوجد مخزون كافٍ للمنتج ({item.ProductId}).");
                }

                // 2) إنشاء رقم فاتورة
                var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6]}";

                // 3) إنشاء الفاتورة (الهيدر)
                var invoice = new Invoice
                {
                    InvoiceNumber = invoiceNumber,
                    InvoiceDate = DateTime.UtcNow,
                    CustomerId = request.CustomerId,
                    CreatedByUserId = request.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    PaymentStatus = PaymentStatus.Pending
                };

                // 4) إضافة تفاصيل الفاتورة
                foreach (var itemRequest in request.Items)
                {
                    var product = await _context.Products.FindAsync(itemRequest.ProductId);
                    if (product == null)
                        throw new InvalidOperationException($"غير موجود المنتج ذو المعرّف ({itemRequest.ProductId}).");

                    var detail = new InvoiceDetail
                    {
                        ProductId = itemRequest.ProductId,
                        // إن لم يكن لديك الحقول التالية في InvoiceDetail، احذفها أو استبدلها بما يناسبك
                        // ProductName = product.ProductName,
                        // ProductCode = product.ProductCode,

                        Quantity = (int)itemRequest.Quantity,
                        UnitPrice = itemRequest.UnitPrice,
                        Discount = itemRequest.Discount,
                        CreatedAt = DateTime.UtcNow
                    };

                    // احسب الإجمالي للسطر (إن كانت لديك دالة)
                    detail.LineTotal = (detail.Quantity * detail.UnitPrice) - Math.Max(0, detail.Discount);
                    if (detail.LineTotal < 0) detail.LineTotal = 0;

                    invoice.InvoiceDetails.Add(detail);
                }

                // 5) حساب الإجماليات
                // لو عندك دالة داخل الكيان:
                invoice.RecalculateTotals();
                // لو لا، يمكنك استخدام:
                // invoice.Subtotal       = invoice.InvoiceDetails.Sum(d => d.Quantity * d.UnitPrice);
                // invoice.DiscountAmount = invoice.InvoiceDetails.Sum(d => d.Discount);
                // invoice.NetAmount      = invoice.InvoiceDetails.Sum(d => d.LineTotal);

                // 6) حفظ الفاتورة
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync(cancellationToken);

                // 7) توليد حركة مخزون (خروج) بناء على الفاتورة
                // استخدم خدمة حركات المخزون المباشرة
                await _stockMovementService.CreateForSalesInvoiceAsync(
                    invoice,
                    invoice.InvoiceDetails,
                    request.WarehouseId,         // المخزن الذي تُصرف منه البضاعة
                    request.CreatedBy            // المستخدم الذي نفّذ العملية
                );

                // أو إن كنت تستخدم InventoryService باسم مختلف:
                // await _inventoryService.CreateSaleTransactionFromInvoiceAsync(invoice, request.CreatedBy);

                // 8) حفظ كل شيء
                await _context.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return invoice.Id; // أو InvoiceNumber لو تحب
            }
            catch
            {
                await transaction.RollbackAsync(cancellationToken);
                throw;
            }
        }
    }

    // نموذج الأمر (Request) للتوضيح
    public record CreateInvoiceCommand(
        int CustomerId,
        int WarehouseId,
        int CreatedBy,
        CreateInvoiceItemDto[] Items
    );

    public record CreateInvoiceItemDto(int ProductId, decimal Quantity, decimal UnitPrice, decimal Discount);
}