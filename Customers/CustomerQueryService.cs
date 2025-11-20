using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using System.Linq;

namespace SalesSystem.Application.Features.Customers
{
    public class CustomerQueryService
    {
        private readonly IApplicationDbContext _db;
        public CustomerQueryService(IApplicationDbContext db) => _db = db;

        public IQueryable<Customer> Query() =>
            _db.Customers.AsNoTracking();

        public IQueryable<Customer> Search(string? term)
        {
            var q = Query();
            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.Trim();
                q = q.Where(c =>
                    (c.CustomerName ?? "").Contains(term) ||
                    (c.Email ?? "").Contains(term) ||
                    (c.Phone ?? "").Contains(term) ||
                    (c.Address ?? "").Contains(term) ||
                    (c.CustomerCode ?? "").Contains(term));
            }
            return q;
        }
    }
}
