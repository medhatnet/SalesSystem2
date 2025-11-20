using MediatR;

namespace SalesSystem.Application.Features.Customers.Commands.UpdateCustomer
{
    public sealed record UpdateCustomerCommand(
        int Id,
        string CustomerName,
        string? Email,
        string? Phone,
        string? Address,
        string? CustomerType,
        string? CustomerCode,
        bool IsActive
    ) : IRequest<bool>;
}