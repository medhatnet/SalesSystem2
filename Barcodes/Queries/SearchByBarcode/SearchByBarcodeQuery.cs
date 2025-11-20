using MediatR;
using SalesSystem.Application.Features.Products.Dtos;
using SalesSystem.Application.Features.Products.DTOs;
using SalesSystem.Domain.DTOs;


namespace SalesSystem.Application.Features.Barcodes.Queries.SearchByBarcode
{
    public class SearchByBarcodeQuery : IRequest<ProductDetailDto>
    {
        public string BarcodeValue { get; set; } = string.Empty;
    }
}