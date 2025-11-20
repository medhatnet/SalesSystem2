using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Customers.Dtos;
using SalesSystem.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Queries.GetCustomerById
{
    public sealed record GetCustomerByIdQuery(int Id) : IRequest<CustomerDto>;

    public sealed class GetCustomerByIdQueryHandler : IRequestHandler<GetCustomerByIdQuery, CustomerDto>
    {
        private readonly IApplicationDbContext _db;
        private readonly IMapper _mapper;
        public GetCustomerByIdQueryHandler(IApplicationDbContext db, IMapper mapper)
        {
            _db = db; _mapper = mapper;
        }

        public async Task<CustomerDto> Handle(GetCustomerByIdQuery request, CancellationToken ct)
        {
            var dto = await _db.Customers
                .AsNoTracking()
                .Where(c => c.Id == request.Id)
                .ProjectTo<CustomerDto>(_mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(ct);

            if (dto is null) throw new KeyNotFoundException($"Customer {request.Id} not found.");
            return dto;
        }
    }
}