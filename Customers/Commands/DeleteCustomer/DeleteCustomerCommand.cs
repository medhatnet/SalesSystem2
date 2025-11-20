// SalesSystem.Application/Features/Customers/Commands/DeleteCustomer/DeleteCustomerCommand.cs
using MediatR;

namespace SalesSystem.Application.Features.Customers.Commands.DeleteCustomer
{
    // سجل بسيط يمثل الأمر لحذف عميل
    public sealed record DeleteCustomerCommand(int Id) : IRequest<bool>;
}
