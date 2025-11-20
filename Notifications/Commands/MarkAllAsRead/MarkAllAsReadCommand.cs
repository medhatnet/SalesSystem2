using MediatR;

namespace SalesSystem.Application.Features.Notifications.Commands.MarkAllAsRead
{
    public class MarkAllAsReadCommand : IRequest<Unit>
    {
        public int UserId { get; set; }
        public string? NotificationType { get; set; }
    }
}