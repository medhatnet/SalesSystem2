using MediatR;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using SalesSystem.Application.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Export.Commands.ExportToExcel
{
    public class ExportToExcelCommandHandler : IRequestHandler<ExportToExcelCommand, byte[]>
    {
        private readonly IApplicationDbContext _context;

        public ExportToExcelCommandHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        }

        public async Task<byte[]> Handle(ExportToExcelCommand request, CancellationToken cancellationToken)
        {
            if (request == null) throw new ArgumentNullException(nameof(request));

            using var package = new ExcelPackage();

            var reportType = (request.ReportType ?? string.Empty).ToLowerInvariant();

            switch (reportType)
            {
                case "products":
                    await ExportProducts(package, request, cancellationToken).ConfigureAwait(false);
                    break;
                case "invoices":
                    await ExportInvoices(package, request, cancellationToken).ConfigureAwait(false);
                    break;
                case "customers":
                    await ExportCustomers(package, request, cancellationToken).ConfigureAwait(false);
                    break;
                default:
                    throw new InvalidOperationException($"نوع التقرير غير معروف: {request.ReportType}");
            }

            return package.GetAsByteArray();
        }

        private async Task ExportProducts(ExcelPackage package, ExportToExcelCommand request, CancellationToken cancellationToken)
        {
            var worksheet = package.Workbook.Worksheets.Add("المنتجات");

            // headers
            worksheet.Cells[1, 1].Value = "كود المنتج";
            worksheet.Cells[1, 2].Value = "اسم المنتج";
            worksheet.Cells[1, 3].Value = "الفئة";
            worksheet.Cells[1, 4].Value = "سعر البيع";
            worksheet.Cells[1, 5].Value = "سعر التكلفة";
            worksheet.Cells[1, 6].Value = "المخزون";
            worksheet.Cells[1, 7].Value = "الحد الأدنى";
            worksheet.Cells[1, 8].Value = "الحالة";

            var query = _context.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (request.CategoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == request.CategoryId.Value);
            }

            var products = await query
                .AsNoTracking()
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            int row = 2;
            foreach (var product in products)
            {
                // تأكد أن أسماء الخصائص تتوافق مع نموذج الـ Product لديك
                worksheet.Cells[row, 1].Value = product.ProductCode;
                worksheet.Cells[row, 2].Value = product.ProductName;
                worksheet.Cells[row, 3].Value = product.Category?.CategoryName;
                worksheet.Cells[row, 4].Value = product.UnitPrice;
                worksheet.Cells[row, 5].Value = product.CostPrice;
                worksheet.Cells[row, 6].Value = product.StockQuantity;
                worksheet.Cells[row, 7].Value = product.MinStockLevel;
                worksheet.Cells[row, 8].Value = product.IsActive ? "نشط" : "غير نشط";
                row++;
            }

            worksheet.Cells.AutoFitColumns();
        }

        private async Task ExportInvoices(ExcelPackage package, ExportToExcelCommand request, CancellationToken cancellationToken)
        {
            var worksheet = package.Workbook.Worksheets.Add("الفواتير");

            // headers
            worksheet.Cells[1, 1].Value = "رقم الفاتورة";
            worksheet.Cells[1, 2].Value = "التاريخ";
            worksheet.Cells[1, 3].Value = "العميل";
            worksheet.Cells[1, 4].Value = "المبلغ الإجمالي";
            worksheet.Cells[1, 5].Value = "الخصم";
            worksheet.Cells[1, 6].Value = "الصافي";
            worksheet.Cells[1, 7].Value = "حالة الدفع";

            var query = _context.Invoices
                .Include(i => i.Customer)
                .AsQueryable();

            if (request.StartDate.HasValue && request.EndDate.HasValue)
            {
                query = query.Where(i => i.InvoiceDate >= request.StartDate.Value && i.InvoiceDate <= request.EndDate.Value);
            }

            var invoices = await query
                .AsNoTracking()
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            int row = 2;
            foreach (var invoice in invoices)
            {
                worksheet.Cells[row, 1].Value = invoice.InvoiceNumber;
                worksheet.Cells[row, 2].Value = invoice.InvoiceDate.ToString("yyyy-MM-dd");
                worksheet.Cells[row, 3].Value = invoice.Customer?.CustomerName;
                worksheet.Cells[row, 4].Value = invoice.TotalAmount;
                worksheet.Cells[row, 5].Value = invoice.DiscountAmount;
                worksheet.Cells[row, 6].Value = invoice.NetAmount;
                worksheet.Cells[row, 7].Value = invoice.PaymentStatus;
                row++;
            }

            worksheet.Cells.AutoFitColumns();
        }

        private async Task ExportCustomers(ExcelPackage package, ExportToExcelCommand request, CancellationToken cancellationToken)
        {
            var worksheet = package.Workbook.Worksheets.Add("العملاء");

            // headers
            worksheet.Cells[1, 1].Value = "كود العميل";
            worksheet.Cells[1, 2].Value = "اسم العميل";
            worksheet.Cells[1, 3].Value = "الهاتف";
            worksheet.Cells[1, 4].Value = "البريد الإلكتروني";
            worksheet.Cells[1, 5].Value = "الرصيد";
            worksheet.Cells[1, 6].Value = "الحالة";

            var customers = await _context.Customers
                .AsNoTracking()
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            int row = 2;
            foreach (var customer in customers)
            {
                worksheet.Cells[row, 1].Value = customer.CustomerCode;
                worksheet.Cells[row, 2].Value = customer.CustomerName;
                worksheet.Cells[row, 3].Value = customer.Phone;
                worksheet.Cells[row, 4].Value = customer.Email;
                worksheet.Cells[row, 5].Value = customer.Balance;
                worksheet.Cells[row, 6].Value = customer.IsActive ? "نشط" : "غير نشط";
                row++;
            }

            worksheet.Cells.AutoFitColumns();
        }
    }
}
