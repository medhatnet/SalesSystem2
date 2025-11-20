using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Commands.UpdateCustomer
{
    public sealed class UpdateCustomerCommandHandler : IRequestHandler<UpdateCustomerCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        public UpdateCustomerCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(UpdateCustomerCommand request, CancellationToken ct)
        {
            var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
            if (entity is null) throw new KeyNotFoundException($"Customer {request.Id} not found.");

            // تفرد الكود إن تغيّر
            if (!string.IsNullOrWhiteSpace(request.CustomerCode))
            {
                var codeTaken = await _db.Customers
                    .AnyAsync(c => c.Id != request.Id && c.CustomerCode == request.CustomerCode, ct);
                if (codeTaken) throw new InvalidOperationException($"Customer code '{request.CustomerCode}' already exists.");
            }

            entity.CustomerName = request.CustomerName.Trim();
            entity.Email = request.Email?.Trim();
            entity.Phone = request.Phone?.Trim();
            entity.Address = request.Address?.Trim();
            entity.CustomerType = request.CustomerType?.Trim();
            entity.CustomerCode = request.CustomerCode?.Trim();
            entity.IsActive = request.IsActive;

            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}