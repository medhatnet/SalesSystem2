using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Commands.CreateCustomer
{
    public sealed class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, int>
    {
        private readonly IApplicationDbContext _db;
        public CreateCustomerCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<int> Handle(CreateCustomerCommand request, CancellationToken ct)
        {
            // تفرد كود العميل إن وُجد
            if (!string.IsNullOrWhiteSpace(request.CustomerCode))
            {
                var codeTaken = await _db.Customers.AnyAsync(c => c.CustomerCode == request.CustomerCode, ct);
                if (codeTaken) throw new InvalidOperationException($"Customer code '{request.CustomerCode}' already exists.");
            }

            var entity = new Customer
            {
                CustomerName = request.CustomerName.Trim(),
                Email = request.Email?.Trim(),
                Phone = request.Phone?.Trim(),
                Address = request.Address?.Trim(),
                CustomerType = request.CustomerType?.Trim(),
                CustomerCode = request.CustomerCode?.Trim(),
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                // Balance يبدأ 0 افتراضيًا
            };

            await _db.Customers.AddAsync(entity, ct);
            await _db.SaveChangesAsync(ct);
            return entity.Id;
        }
    }
}