using MediatR;
using SalesSystem.Application.Features.Notifications.DTOs;

namespace SalesSystem.Application.Features.Notifications.Queries.GetNotificationStats
{
    public class GetNotificationStatsQuery : IRequest<NotificationStatsDto>
    {
        public int UserId { get; set; }
    }
}