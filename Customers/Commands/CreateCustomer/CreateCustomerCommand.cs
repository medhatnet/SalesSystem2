using MediatR;

namespace SalesSystem.Application.Features.Customers.Commands.CreateCustomer
{
    public sealed record CreateCustomerCommand(
        string CustomerName,
        string? Email,
        string? Phone,
        string? Address,
        string? CustomerType,
        string? CustomerCode,
        bool IsActive = true
    ) : IRequest<int>;
}