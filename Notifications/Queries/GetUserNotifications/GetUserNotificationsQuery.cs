using MediatR;
using SalesSystem.Application.Features.Notifications.DTOs;

namespace SalesSystem.Application.Features.Notifications.Queries.GetUserNotifications
{
    public class GetUserNotificationsQuery : IRequest<System.Collections.Generic.List<NotificationDto>>
    {
        public int UserId { get; set; }
        public bool? UnreadOnly { get; set; } = false;
        public string? NotificationType { get; set; }
        public int? PageNumber { get; set; } = 1;
        public int? PageSize { get; set; } = 20;
    }
}