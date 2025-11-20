// Application/Features/Invoices/Queries/GetAllInvoices/GetAllInvoicesQueryHandler.cs
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SalesSystem.Domain.DTOs;
using SalesSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Invoices.Queries.GetAllInvoices
{
    public class GetAllInvoicesQueryHandler : IRequestHandler<GetAllInvoicesQuery, List<InvoiceListDto>>
    {
        private readonly IApplicationDbContext _context;
        private readonly ILogger<GetAllInvoicesQueryHandler> _logger;

        public GetAllInvoicesQueryHandler(
            IApplicationDbContext context,
            ILogger<GetAllInvoicesQueryHandler> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<InvoiceListDto>> Handle(GetAllInvoicesQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Invoices
                .Include(i => i.Customer)
                .Include(i => i.User)
                .AsQueryable();

            // تطبيق الفلاتر
            if (!string.IsNullOrEmpty(request.Status))
            {
                query = query.Where(i => i.Status == request.Status);
            }

            if (!string.IsNullOrEmpty(request.CustomerName))
            {
                query = query.Where(i => i.Customer.CustomerName.Contains(request.CustomerName));
            }

            if (request.StartDate.HasValue)
            {
                query = query.Where(i => i.InvoiceDate >= request.StartDate.Value);
            }

            if (request.EndDate.HasValue)
            {
                query = query.Where(i => i.InvoiceDate <= request.EndDate.Value);
            }

            var invoices = await query
                .OrderByDescending(i => i.CreatedAt)
                .Select(i => new InvoiceListDto
                {
                    Id = i.Id,
                    InvoiceNumber = i.InvoiceNumber,
                    InvoiceDate = i.InvoiceDate,
                    CustomerId = i.CustomerId,
                    CustomerName = i.Customer.CustomerName,
                    UserName = (i.User + " " + i.User).Trim(),
                    TotalAmount = i.TotalAmount,
                    PaymentMethod = i.PaymentMethod,
                    Status = i.Status,
                    CreatedAt = i.CreatedAt
                })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Retrieved {Count} invoices with filters: Status={Status}, Customer={Customer}, StartDate={StartDate}, EndDate={EndDate}",
                invoices.Count, request.Status, request.CustomerName, request.StartDate, request.EndDate);

            return invoices;
        }
    }
}