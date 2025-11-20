using MediatR;
using SalesSystem.Application.Features.Customers.Dtos;
using System.Collections.Generic;


namespace SalesSystem.Application.Features.Customers.Queries.GetAllCustomers
{
    public class GetAllCustomersQuery : IRequest<List<CustomerDto>>
    {
        public bool? IncludeInactive { get; set; }
        public string? SearchTerm { get; set; }
        public decimal? MinBalance { get; set; }
        public decimal? MaxBalance { get; set; }
    }
}