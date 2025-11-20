using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Common.Models;
using SalesSystem.Application.Features.Categories.Dtos;
using SalesSystem.Application.Features.Products.Dtos;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Categories.Queries.GetCategoriesPaged
{
    public sealed class GetCategoriesPagedQueryHandler : IRequestHandler<GetCategoriesPagedQuery, PagedResult<CategoryDto>>
    {
        private readonly IApplicationDbContext _db;
        private readonly IMapper _mapper;

        public GetCategoriesPagedQueryHandler(IApplicationDbContext db, IMapper mapper)
        {
            _db = db;
            _mapper = mapper;
        }

        public async Task<PagedResult<CategoryDto>> Handle(GetCategoriesPagedQuery request, CancellationToken ct)
        {
            var baseQuery = _db.Categories
                .AsNoTracking();

            // بحث
            if (!string.IsNullOrWhiteSpace(request.Term))
            {
                var term = request.Term.Trim();
                baseQuery = baseQuery.Where(c =>
                    (c.Name ?? "").Contains(term) ||
                    (c.Description ?? "").Contains(term));
            }

            // ترتيب
            IQueryable<Category> ordered = (IQueryable<Category>)baseQuery;
            switch ((request.Sort ?? "name").ToLowerInvariant())
            {
                case "created": ordered = (IQueryable<Category>)(request.Desc ? baseQuery.OrderByDescending(c => c.CreatedAt) : baseQuery.OrderBy(c => c.CreatedAt)); break;
                case "active": ordered = (IQueryable<Category>)(request.Desc ? baseQuery.OrderByDescending(c => c.IsActive) : baseQuery.OrderBy(c => c.IsActive)); break;
                default: ordered = (IQueryable<Category>)(request.Desc ? baseQuery.OrderByDescending(c => c.Name) : baseQuery.OrderBy(c => c.Name)); break;
            }

            var total = await ordered.CountAsync(ct);

            var items = await ordered
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .ProjectTo<CategoryDto>(_mapper.ConfigurationProvider)
                .ToListAsync(ct);

            return new PagedResult<CategoryDto>
            {
                Items = items,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = total
            };
        }
    }
}