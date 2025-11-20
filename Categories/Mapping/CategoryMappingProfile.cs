using AutoMapper;
using SalesSystem.Application.Features.Categories.Dtos;
using SalesSystem.Domain.Entities;
using SalesSystem.Domain.Entities.Inventory;

namespace SalesSystem.Application.Features.Categories.Mapping
{
    public sealed class CategoryMappingProfile : Profile
    {
        public CategoryMappingProfile()
        {
            CreateMap<Category, CategoryDto>()
                .ForMember(d => d.ParentName, opt => opt.Ignore()); // إن لم تكن علاقة Parent موجودة الآن
        }
    }
}