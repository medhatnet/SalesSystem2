using MediatR;
using SalesSystem.Application.Common.Models;
using SalesSystem.Application.Features.Customers.Dtos;
using SalesSystem.Application.Features.Products.Dtos;

namespace SalesSystem.Application.Features.Customers.Queries.GetCustomersPaged
{
    public sealed record GetCustomersPagedQuery(
        int Page = 1,
        int PageSize = 20,
        string? Term = null,
        string? Sort = "name", // name, created, balance
        bool Desc = false
    ) : IRequest<PagedResult<CustomerDto>>
    {
        public string Search { get; set; }
        public string SortBy { get; set; }
        public int PageNumber { get; set; }
    }
}