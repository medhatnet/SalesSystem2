// Application/Features/Invoices/Queries/GetAllInvoices/GetAllInvoicesQuery.cs
using MediatR;
using SalesSystem.Domain.DTOs;
using System;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Invoices.Queries.GetAllInvoices
{
    public class GetAllInvoicesQuery : IRequest<List<InvoiceListDto>>
    {
        public string Status { get; set; }
        public string CustomerName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string CreatedBy { get; set; }

        public GetAllInvoicesQuery(string status = null, string customerName = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            Status = status;
            CustomerName = customerName;
            StartDate = startDate;
            EndDate = endDate;
        }
    }
}