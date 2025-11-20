using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;
using System.Linq;

namespace SalesSystem.Application.Features.Categories
{
    /// <summary>خدمة استعلامات الفئات (Categories) للقراءة فقط.</summary>
    public class CategoryQueryService
    {
        private readonly IApplicationDbContext _db;
        public CategoryQueryService(IApplicationDbContext db) => _db = db;

        public IQueryable<Category> GetCategoriesQuery()
        {
            return (IQueryable<Category>)_db.Categories.AsNoTracking();
        }

        public IQueryable<Category> Search(string? term)
        {
            var q = GetCategoriesQuery();

            if (!string.IsNullOrWhiteSpace(term))
            {
                term = term.Trim();
                q = q.Where(c =>
                    (c.Name ?? "").Contains(term) ||
                    (c.Description ?? "").Contains(term));
            }
            return q;
        }
    }
}