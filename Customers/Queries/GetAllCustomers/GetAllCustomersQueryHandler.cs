using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Customers.Dtos;
using SalesSystem.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Queries.GetAllCustomers
{
    public class GetAllCustomersQueryHandler : IRequestHandler<GetAllCustomersQuery, List<CustomerDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetAllCustomersQueryHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new System.ArgumentNullException(nameof(context));
        }

        public async Task<List<CustomerDto>> Handle(GetAllCustomersQuery request, CancellationToken cancellationToken)
        {
            if (request == null) return new List<CustomerDto>();

            var query = _context.Customers.AsQueryable();

            // التصفية حسب النشاط
            if (!request.IncludeInactive.GetValueOrDefault())
            {
                query = query.Where(c => c.IsActive);
            }

            // البحث (اسم / كود / هاتف / إيميل)
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var term = request.SearchTerm.Trim();
                query = query.Where(c =>
                    c.CustomerName.Contains(term) ||
                    c.CustomerCode.Contains(term) ||
                    c.Phone.Contains(term) ||
                    c.Email.Contains(term));
            }

            // التصفية حسب الرصيد
            if (request.MinBalance.HasValue)
            {
                query = query.Where(c => c.Balance >= request.MinBalance.Value);
            }

            if (request.MaxBalance.HasValue)
            {
                query = query.Where(c => c.Balance <= request.MaxBalance.Value);
            }

            var customers = await query
                .AsNoTracking() // لأننا نعيد DTO فقط
                .OrderBy(c => c.CustomerName)
                .Select(c => new CustomerDto
                {
                    // تأكد أن هذه الحقول تطابق الـ Entity/DTO في مشروعك
                    Id = c.Id,        // غالباً اسم الحقل في الـ Entity هو CustomerId
                    Code = c.CustomerCode,
                    Name = c.CustomerName,
                    Phone = c.Phone,
                    Email = c.Email,
                    Address = c.Address,
                    Balance = c.Balance,
                    IsActive = c.IsActive,
                    CreatedDate = c.CreatedDate
                })
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return customers;
        }
    }
}
