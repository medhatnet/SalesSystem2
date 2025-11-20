using MediatR;
using SalesSystem.Application.Features.Categories.Dtos;

namespace SalesSystem.Application.Features.Categories.Queries.GetCategoryById
{
    public sealed record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto>;
}