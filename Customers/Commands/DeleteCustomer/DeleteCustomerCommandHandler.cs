using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Customers.Commands.DeleteCustomer
{
  
    public sealed class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, bool>
    {
        private readonly IApplicationDbContext _db;
        public DeleteCustomerCommandHandler(IApplicationDbContext db) => _db = db;

        public async Task<bool> Handle(DeleteCustomerCommand request, CancellationToken ct)
        {
            var entity = await _db.Customers.FirstOrDefaultAsync(c => c.Id == request.Id, ct);
            if (entity is null) return false;

            var hasInvoices = await _db.Invoices.AnyAsync(i => i.CustomerId == request.Id, ct);
            var hasPayments = await _db.Payments.AnyAsync(p => p.CustomerId == request.Id, ct);
            if (hasInvoices || hasPayments)
                throw new InvalidOperationException("Cannot delete a customer with related invoices/payments. Disable instead.");

            _db.Customers.Remove(entity);
            await _db.SaveChangesAsync(ct);
            return true;
        }
    }
}