// Application/Features/Invoices/Queries/GetInvoiceById/GetInvoiceByIdQuery.cs
using MediatR;
using SalesSystem.Application.Features.Invoices.DTOs;
using SalesSystem.Domain.DTOs;

namespace SalesSystem.Application.Features.Invoices.Queries.GetInvoiceById
{
    public class GetInvoiceByIdQuery : IRequest<InvoiceDto>
    {
        public int Id { get; set; }

        public GetInvoiceByIdQuery(int id)
        {
            Id = id;
        }
    }
}