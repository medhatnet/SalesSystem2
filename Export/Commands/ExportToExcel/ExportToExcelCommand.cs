using MediatR;
using System;

namespace SalesSystem.Application.Features.Export.Commands.ExportToExcel
{
    public class ExportToExcelCommand : IRequest<byte[]>
    {
        public string ReportType { get; set; } = string.Empty; // "Products", "Invoices", "Customers"
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? CategoryId { get; set; }
    }
}