using MediatR;

namespace SalesSystem.Application.Features.Categories.Commands.UpdateCategory
{
    public sealed record UpdateCategoryCommand(
        int Id,
        string Name,
        string Description,
        bool IsActive,
        int? ParentId = null
    ) : IRequest<bool>;
}