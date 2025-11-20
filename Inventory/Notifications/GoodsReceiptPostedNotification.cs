using MediatR;
using SalesSystem.Domain.Entities.Inventory;
using SalesSystem.Domain.Entities.Purchases;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Inventory.Notifications
{
    public record GoodsReceiptPostedNotification(
        GoodsReceipt Receipt,
        List<GoodsReceiptDetail> Details,
        int UserId
    ) : INotification;
}
