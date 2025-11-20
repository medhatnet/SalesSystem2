using MediatR;
using SalesSystem.Domain.Entities.Inventory;
using System.Collections.Generic;

namespace SalesSystem.Application.Features.Inventory.Notifications
{
    public record StockAdjustmentAppliedNotification(
        StockAdjustment Adjustment,
        List<StockAdjustmentDetail> Details,
        int UserId
    ) : INotification;
}
