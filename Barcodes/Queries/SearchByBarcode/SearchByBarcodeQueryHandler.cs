using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Products.Dtos;
using SalesSystem.Application.Features.Products.DTOs;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.DTOs;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Barcodes.Queries.SearchByBarcode
{
    public class SearchByBarcodeQueryHandler : IRequestHandler<SearchByBarcodeQuery, ProductDetailDto?>
    {
        private readonly IApplicationDbContext _context;

        public SearchByBarcodeQueryHandler(IApplicationDbContext context)
        {
            _context = context ?? throw new System.ArgumentNullException(nameof(context));
        }

        public async Task<ProductDetailDto?> Handle(SearchByBarcodeQuery request, CancellationToken cancellationToken)
        {
            if (request == null) return null;
            if (string.IsNullOrWhiteSpace(request.BarcodeValue)) return null;

            // نستخدم AsNoTracking لأننا نعيد DTO فقط (لا نعدل الكيانات لاحقاً)
            var barcode = await _context.ProductBarcodes
                .AsNoTracking()
                .Include(b => b.Product)
                    .ThenInclude(p => p.Category)
                .FirstOrDefaultAsync(b => b.BarcodeValue == request.BarcodeValue && b.Product.IsActive, cancellationToken);

            if (barcode?.Product == null)
                return null;

            var product = barcode.Product;

            return new ProductDetailDto
            {
                Id = product.ProductId,
                Code = product.ProductCode,
                Name = product.ProductName,
                Description = product.Description,
                CategoryName = product.Category?.CategoryName,
                StockQuantity = product.StockQuantity,
                MinimumStock = product.MinStockLevel,
                IsActive = product.IsActive,
                CreatedAt = product.CreatedDate,
                UpdatedAt = product.UpdatedDate
            };
        }
    }
}
