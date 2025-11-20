using MediatR;
using SalesSystem.Application.Features.Notifications.DTOs;

namespace SalesSystem.Application.Features.Notifications.Commands.CreateNotification
{
    public class CreateNotificationCommand : IRequest<int>
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public int? RelatedId { get; set; }
        public int? UserId { get; set; }
    }
}