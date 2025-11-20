using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Application.Features.Inventory.Interfaces;
using SalesSystem.Application.Features.Payments.Interfaces;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities.Sales;
using SalesSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Sales.Commands.CreateInvoice
{
    // ===== نماذج الطلب =====
    public class CreateInvoiceCommand
    {
        public int CustomerId { get; set; }
        public int CreatedBy { get; set; }
        public List<CreateInvoiceItemRequest> Items { get; set; } = new();
        // اختياري: دفع مبلغ فقط عند الإنشاء
        public decimal? AmountOnlyPayment { get; set; } // null أو 0 => بدون دفع
        public int WarehouseId { get; set; }            // المخزن المصروف منه (إن كنت تحتاجه لحركة المخزون)
    }

    public class CreateInvoiceItemRequest
    {
        public int ProductId { get; set; }
        public decimal Quantity { get; set; }   // اجعلها decimal لمرونة الوحدات
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
    }

    // ===== معالج الأمر =====
    public class CreateInvoiceCommandHandler
    {
        private readonly IApplicationDbContext _context;
        private readonly IInventoryService _inventoryService;
        private readonly IPaymentService _paymentService;     // للدفع الاختياري
        private readonly IStockMovementService _stockMovementService; // لو لديك خدمة حركات مخزون مستقلة
        private readonly ILogger<CreateInvoiceCommandHandler> _logger;

        public CreateInvoiceCommandHandler(
            IApplicationDbContext context,
            IInventoryService inventoryService,
            IPaymentService paymentService,
            IStockMovementService stockMovementService,
            ILogger<CreateInvoiceCommandHandler> logger)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _inventoryService = inventoryService ?? throw new ArgumentNullException(nameof(inventoryService));
            _paymentService = paymentService ?? throw new ArgumentNullException(nameof(paymentService));
            _stockMovementService = stockMovementService ?? throw new ArgumentNullException(nameof(stockMovementService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public string Pending { get;  set; }

        public async Task<int> Handle(CreateInvoiceCommand request, InvoicePaymentStatus invoicePaymentStatus, CancellationToken cancellationToken)
        {
            // ===== 0) تحقق من الطلب =====
            if (request is null)
                throw new ArgumentNullException(nameof(request));

            if (request.Items is null || request.Items.Count == 0)
                throw new InvalidOperationException("لا توجد بنود في الفاتورة.");

            if (request.Items.Any(i => i.Quantity <= 0))
                throw new InvalidOperationException("الكمية لكل بند يجب أن تكون أكبر من صفر.");

            if (request.Items.Any(i => i.UnitPrice < 0))
                throw new InvalidOperationException("سعر الوحدة لا يمكن أن يكون سالبًا.");

            // ===== 1) احصل على المنتجات المطلوبة دفعة واحدة لتفادي N+1 =====
            var productIds = request.Items.Select(i => i.ProductId).Distinct().ToArray();

            var products = await _context.Products
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, cancellationToken);

            // تحقق من وجود كل منتج
            foreach (var id in productIds)
            {
                if (!products.TryGetValue(id, out var _))
                    throw new InvalidOperationException($"المنتج غير موجود (Id={id}).");
            }

            // ===== 2) تحقق من توفر المخزون لكل صنف قبل الإنشاء =====
            foreach (var item in request.Items)
            {
                var isAvailable = await _inventoryService
                    .ValidateStockAvailabilityAsync(item.ProductId, item.Quantity, cancellationToken);

                if (!isAvailable)
                    throw new InvalidOperationException($"لا يوجد مخزون كافٍ للمنتج (Id={item.ProductId}).");
            }

            // ===== 3) ابدأ المعاملة من Database =====
            await using var tx = await _context.BeginTransactionAsync(cancellationToken);

            try
            {
                // ===== 4) أنشئ رقم فاتورة فريد =====

                // داخل الميثود/الـ Handler
                var invoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}".Substring(0, 20);

                var invoice = new Invoice
                {
                    InvoiceNumber = invoiceNumber,
                    InvoiceDate = DateTime.UtcNow,
                    CustomerId = request.CustomerId,
                    CreatedByUserId = request.CreatedBy,
                    CreatedAt = DateTime.UtcNow,
                    PaymentStatus = PaymentStatus.Pending, // <-- تعيين صحيح
                    InvoiceDetails = new List<InvoiceDetail>()
                };

                // إضافة تفاصيل الفاتورة
                foreach (var item in request.Items)
                {
                    // تأكد أن item.Quantity, item.UnitPrice لها أنواع صحيحة
                    var detail = new InvoiceDetail
                    {
                        ProductId = item.ProductId,
                        Quantity = (int)item.Quantity, // أو فقط item.Quantity إذا كان int
                        UnitPrice = item.UnitPrice,
                        Discount = Math.Max(0m, item.Discount), // تأكد من نوع decimal
                        CreatedAt = DateTime.UtcNow
                    };

                    // احتساب سعر السطر بشكل آمن
                    var lineTotal = (detail.Quantity * detail.UnitPrice) - detail.Discount;
                    detail.TotalPrice = lineTotal < 0 ? 0 : lineTotal;

                    invoice.InvoiceDetails.Add(detail);
                }

                // تحقق أن هناك تفاصيل
                if (!invoice.InvoiceDetails.Any())
                    throw new InvalidOperationException("لا يمكن إنشاء فاتورة بدون تفاصيل.");

                // احفظها في الداتا بيز
                _context.Invoices.Add(invoice);
                await _context.SaveChangesAsync(cancellationToken);


                // ===== 9) إنشاء حركات المخزون (خروج من المخزن) بناءً على الفاتورة =====
                // إن كانت لديك خدمة حركات مستقلة:
                await _stockMovementService.CreateForSalesInvoiceAsync(
                    invoice,
                    invoice.InvoiceDetails,
                    request.WarehouseId,
                    request.CreatedBy
                );

                // أو البديل عبر خدمة المخزون:
                // await _inventoryService.CreateSaleTransactionFromInvoiceAsync(invoice, request.CreatedBy, cancellationToken);

                // ===== 10) دفع مبلغ فقط (اختياري) =====
                if (request.AmountOnlyPayment.HasValue && request.AmountOnlyPayment.Value > 0m)
                {
                    var paymentDto = new Features.Payments.DTOs.CreateAmountOnlyPaymentRequest
                    {
                        SaleId = invoice.Id,
                        Amount = request.AmountOnlyPayment.Value,
                        CreatedByUserId = request.CreatedBy,
                        Notes = "Cash Amount Only at invoice creation"
                    };

                    // بعد استدعاء خدمة الدفع
                    var paymentResult = await _paymentService.AddAmountOnlyPaymentAsync(paymentDto, cancellationToken);

                    // إذا انتهت الفاتورة (SaleRemaining <= 0) اعتبرها مدفوعة بالكامل
                    if (paymentResult.SaleRemaining <= 0m)
                    {
                        invoice.PaymentStatus = (PaymentStatus)InvoicePaymentStatus.Paid; // <-- إذا نوع PaymentStatus هو enum
                    }
                    else
                    {
                        invoice.PaymentStatus = (PaymentStatus)InvoicePaymentStatus.PartialPaid;
                    }

                    _context.Invoices.Update(invoice);
                    await _context.SaveChangesAsync(cancellationToken);


                   
                }

                // ===== 11) إنهاء المعاملة =====
                await tx.CommitAsync(cancellationToken);
                _logger.LogInformation("تم إنشاء الفاتورة {InvoiceNumber} (Id={InvoiceId}) بنجاح.", invoice.InvoiceNumber, invoice.Id);

                return invoice.Id; // يمكنك إعادة InvoiceNumber بدلًا منه إذا أردت
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "فشل إنشاء الفاتورة بسبب خطأ غير متوقع.");
                throw;
            }
        }
    }
}