using System;

namespace SalesSystem.Application.Features.Categories.Dtos
{
    public sealed class CategoryDto
    {
        public int Id { get; init; }
        public string Name { get; init; } = default!;
        public string? Description { get; init; }
        public bool IsActive { get; init; } = true;
        public DateTime CreatedAt { get; init; }

        // إن أردت هيكل هرمي لاحقًا:
        public int? ParentId { get; init; }
        public string? ParentName { get; init; }
        public int CategoryId { get; internal set; }
        public string CategoryName { get; internal set; }
        public int ParentCategoryId { get; internal set; }
        public string ParentCategoryName { get; internal set; }
        public int ProductCount { get; internal set; }
    }
}