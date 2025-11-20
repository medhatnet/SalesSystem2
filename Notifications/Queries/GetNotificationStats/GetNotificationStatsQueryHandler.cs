using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Notifications.DTOs;
using SalesSystem.Application.Interfaces;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace SalesSystem.Application.Features.Notifications.Queries.GetNotificationStats
{
    public class GetNotificationStatsQueryHandler : IRequestHandler<GetNotificationStatsQuery, NotificationStatsDto>
    {
        private readonly IApplicationDbContext _context;

        public GetNotificationStatsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<NotificationStatsDto> Handle(GetNotificationStatsQuery request, CancellationToken cancellationToken)
        {
            var notifications = _context.Notifications
                .Where(n => n.IsActive && (n.UserId == null || n.UserId == request.UserId));

            var stats = new NotificationStatsDto
            {
                TotalNotifications = await notifications.AsNoTracking().CountAsync(cancellationToken),
                UnreadCount = await notifications.AsNoTracking().CountAsync(n => !n.IsRead, cancellationToken),
                StockAlerts = await notifications.AsNoTracking().CountAsync(n => n.NotificationType == "Stock" && !n.IsRead, cancellationToken),
                SystemAlerts = await notifications.AsNoTracking().CountAsync(n => n.NotificationType == "System" && !n.IsRead, cancellationToken),
                InvoiceAlerts = await notifications.AsNoTracking().CountAsync(n => n.NotificationType == "Invoice" && !n.IsRead, cancellationToken)
            };

            return stats;
        }
    }
}