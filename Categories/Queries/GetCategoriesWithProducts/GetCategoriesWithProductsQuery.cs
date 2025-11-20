using MediatR;
using SalesSystem.Application.Features.Categories.Dtos;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Categories.Queries.GetCategoriesWithProducts
{
    public class GetCategoriesWithProductsQuery : IRequest<List<CategoryWithProductsDto>>
    {
        public bool? OnlyActiveProducts { get; set; } = true;
        public int? MinStockLevel { get; set; }
    }
}