using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Application.Features.Invoices.DTOs;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Invoices.Queries.GetInvoiceById
{
    public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<GetInvoiceByIdQueryHandler> _logger;

        public GetInvoiceByIdQueryHandler(IApplicationDbContext context, ILogger<GetInvoiceByIdQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<InvoiceDto> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            // جلب الفاتورة مع العلاقات اللازمة
            var invoice = await _context.Invoices
                .AsNoTracking()
                .Include(i => i.Customer)
                .Include(i => i.InvoiceDetails)               // اسم الـ navigation لديك قد يكون InvoiceDetails أو InvoiceItems
                    .ThenInclude(ii => ii.Product)
                .Include(i => i.User)
                .FirstOrDefaultAsync(i => i.Id == request.Id, cancellationToken);

            if (invoice == null)
            {
                _logger.LogWarning("Invoice with ID {InvoiceId} not found", request.Id);
                return null;
            }

            // تحويل إلى DTO
            var invoiceDto = new InvoiceDto
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.InvoiceDate,
                CustomerId = invoice.CustomerId,
                CustomerName = invoice.Customer?.CustomerName,
                UserId = invoice.CreatedByUserId,
                UserName = invoice.User?.FullName,
                SubTotal = invoice.SubTotal,
                TaxAmount = invoice.TaxTotal,
                DiscountAmount = invoice.DiscountTotal,
                TotalAmount = invoice.TotalAmount,
                PaymentMethod = invoice.PaymentMethod,
                // إذا لديك PaymentStatus enum، حوله إلى string أو إلى نوع DTO مناسب:
                PaymentStatus = invoice.PaymentStatus.ToString(),
                Notes = invoice.Notes,
                CreatedAt = invoice.CreatedAt,
                UpdatedAt = (System.DateTime)invoice.UpdatedAt,
                InvoiceItems = invoice.InvoiceDetails?.Select(ii => new InvoiceItemDto
                {
                    Id = ii.Id,
                    ProductId = ii.ProductId,
                    ProductName = ii.Product?.Name,
                    Quantity = ii.Quantity,
                    UnitPrice = ii.UnitPrice,
                    Discount = ii.Discount,
                    TotalPrice = ii.TotalPrice,
                    Notes = ii.Notes
                }).ToList() ?? new List<InvoiceItemDto>()
            };

            return invoiceDto;
        }
    }
}
