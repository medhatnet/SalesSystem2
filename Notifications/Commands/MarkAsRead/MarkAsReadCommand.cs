using MediatR;

namespace SalesSystem.Application.Features.Notifications.Commands.MarkAsRead
{
    public class MarkAsReadCommand : IRequest<Unit>
    {
        public int NotificationId { get; set; }
        public int UserId { get; set; }
    }
}