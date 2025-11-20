using MediatR;
using SalesSystem.Application.Features.Categories.Dtos;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Categories.Queries.GetAllCategories
{
    public class GetAllCategoriesQuery : IRequest<List<CategoryDto>>
    {
        // يمكن إضافة معاملات للتصفية إذا لزم الأمر
        public bool? IncludeInactive { get; set; }
    }
}