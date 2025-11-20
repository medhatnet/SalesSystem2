using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Common.Models;
using SalesSystem.Application.Features.Customers.Dtos;
using SalesSystem.Application.Features.Products.Dtos;
using SalesSystem.Application.Interfaces;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Queries.GetCustomersPaged
{
    public sealed class GetCustomersPagedQueryHandler : IRequestHandler<GetCustomersPagedQuery, PagedResult<CustomerDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly IMapper _mapper;

        public GetCustomersPagedQueryHandler(IApplicationDbContext db, IMapper mapper)
        {
            _db = db; _mapper = mapper;
        }

        public async Task<PagedResult<CustomerDto>> Handle(GetCustomersPagedQuery request, CancellationToken ct)
        {
            var baseQuery = _db.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Term))
            {
                var term = request.Term.Trim();
                baseQuery = baseQuery.Where(c =>
                    (c.CustomerName ?? "").Contains(term)
                    || (c.Email ?? "").Contains(term)
                    || (c.Phone ?? "").Contains(term)
                    || (c.Address ?? "").Contains(term));
            }

            IQueryable<Domain.Entities.Customer> ordered = baseQuery;
            switch ((request.Sort ?? "name").ToLowerInvariant())
            {
                case "created": ordered = request.Desc ? baseQuery.OrderByDescending(c => c.CreatedDate) : baseQuery.OrderBy(c => c.CreatedDate); break;
                case "balance": ordered = request.Desc ? baseQuery.OrderByDescending(c => c.Balance) : baseQuery.OrderBy(c => c.Balance); break;
                default: ordered = request.Desc ? baseQuery.OrderByDescending(c => c.CustomerName) : baseQuery.OrderBy(c => c.CustomerName); break;
            }

            var total = await ordered.CountAsync(ct);

            var items = await ordered
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
                .ToListAsync(ct);

            return new PagedResult<CustomerDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }
    }
}