using AutoMapper;
using SalesSystem.Application.Features.Customers.Dtos;
using SalesSystem.Domain.Entities;

namespace SalesSystem.Application.Features.Customers.Mapping
{
    public sealed class CustomerMappingProfile : Profile
    {
    
            public CustomerMappingProfile()
            {
                CreateMap<Customer, CustomerDto>()
                    .ForMember(d => d.CustomerId, m => m.MapFrom(s => s.Id))
                    .ForMember(d => d.CustomerName, m => m.MapFrom(s => s.CustomerName))
                    .ForMember(d => d.Phone, m => m.MapFrom(s => s.Phone))
                    .ForMember(d => d.Address, m => m.MapFrom(s => s.Address))
                    .ForMember(d => d.IsActive, m => m.MapFrom(s => s.IsActive));
            }
        }
   
}
