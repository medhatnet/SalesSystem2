using MediatR;
using SalesSystem.Domain.Entities.Sales;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Inventory.Notifications
{
    public record SalesInvoicePostedNotification(
        Invoice Invoice,
        List<InvoiceDetail> Details,
        int WarehouseId,
        int UserId
    ) : INotification;
}
