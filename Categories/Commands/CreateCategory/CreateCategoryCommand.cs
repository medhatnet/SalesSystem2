using MediatR;

namespace SalesSystem.Application.Features.Categories.Commands.CreateCategory
{
    public sealed record CreateCategoryCommand(
        string Name,
        string Description,
        bool IsActive = true,
        int? ParentId = null // اختياري لو أردت هرمي لاحقًا
    ) : IRequest<int>;
}