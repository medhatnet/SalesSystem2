using MediatR;
using SalesSystem.Application.Common.Models;
using SalesSystem.Application.Features.Categories.Dtos;
using SalesSystem.Application.Features.Products.Dtos;

namespace SalesSystem.Application.Features.Categories.Queries.GetCategoriesPaged
{
    public sealed record GetCategoriesPagedQuery(
        int Page = 1,
        int PageSize = 20,
        string? Term = null,
        string? Sort = "name",
        bool Desc = false
    ) : IRequest<PagedResult<CategoryDto>>;
}