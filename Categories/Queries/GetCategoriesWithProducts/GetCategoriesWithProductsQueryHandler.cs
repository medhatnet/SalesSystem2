using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Categories.Dtos;
using SalesSystem.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Categories.Queries.GetCategoriesWithProducts
{
    public class GetCategoriesWithProductsQueryHandler : IRequestHandler<GetCategoriesWithProductsQuery, List<CategoryWithProductsDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetCategoriesWithProductsQueryHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new System.ArgumentNullException(nameof(context));
        }

        public async Task<List<CategoryWithProductsDto>> Handle(GetCategoriesWithProductsQuery request, CancellationToken cancellationToken)
        {
            if (request == null) return new List<CategoryWithProductsDto>();

            // استخدم قيمة افتراضية إذا كانت null
            bool onlyActiveProducts = request.OnlyActiveProducts.GetValueOrDefault(false);

            var categoriesQuery = _context.Categories
                .AsNoTracking()
                .Where(c => c.IsActive);

            var result = await categoriesQuery
                .OrderBy(c => c.CategoryName)
                .Select(c => new CategoryWithProductsDto
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    ParentCategoryId = c.ParentCategoryId,
                    // حساب عدد المنتجات النشطة ضمن الفئة (يمكن ترجمته إلى SQL)
                    ProductCount = _context.Products.Count(p => p.CategoryId == c.CategoryId && p.IsActive),
                    // حساب القيمة الإجمالية للمخزون ضمن الفئة مع تطبيق شروط OnlyActiveProducts و MinStockLevel
                    TotalStockValue = _context.Products
                        .Where(p => p.CategoryId == c.CategoryId && p.IsActive
                                    && (!onlyActiveProducts || p.StockQuantity > 0)
                                    && (!request.MinStockLevel.HasValue || p.StockQuantity >= request.MinStockLevel.Value))
                        .Sum(p => (decimal?)(p.StockQuantity * p.Price)) ?? 0m,
                    // جلب قائمة المنتجات كـ DTO عبر استعلام فرعي (قابل للترجمة إلى SQL)
                    Products = _context.Products
                        .Where(p => p.CategoryId == c.CategoryId && p.IsActive
                                    && (!onlyActiveProducts || p.StockQuantity > 0)
                                    && (!request.MinStockLevel.HasValue || p.StockQuantity >= request.MinStockLevel.Value))
                        .Select(p => new CategoryProductDto
                        {
                            ProductId = p.ProductId,
                            ProductCode = p.ProductCode,
                            ProductName = p.ProductName,
                            UnitPrice = p.Price,
                            StockQuantity = p.StockQuantity,
                            IsActive = p.IsActive
                        })
                        .ToList()
                })
                // فقط الفئات التي تحتوي على منتجات بعد تطبيق الفلاتر
                .Where(cat => cat.Products.Any())
                .OrderBy(cat => cat.CategoryName)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);

            return result;
        }
    }

    // DTOs (يمكن نقلها لملف منفصل حسب تنظيم المشروع)
    public class CategoryWithProductsDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public int? ParentCategoryId { get; set; }
        public int ProductCount { get; set; }
        public decimal TotalStockValue { get; set; }
        public List<CategoryProductDto> Products { get; set; } = new List<CategoryProductDto>();
    }

    public class CategoryProductDto
    {
        public int ProductId { get; set; }
        public string ProductCode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; }
    }
}
