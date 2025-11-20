using MediatR;
using SalesSystem.Application.Interfaces;
using SalesSystem.Domain.Entities;
using System;
using System.Threading;
using System.Threading.Tasks;


namespace SalesSystem.Application.Features.Notifications.Commands.CreateNotification
{
    public class CreateNotificationCommandHandler : IRequestHandler<CreateNotificationCommand, int>
    {
        private readonly IApplicationDbContext _context;

        public CreateNotificationCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> Handle(CreateNotificationCommand request, CancellationToken cancellationToken)
        {
            var notification = new Notification
            {
                Title = request.Title,
                Message = request.Message,
                NotificationType = request.NotificationType,
                RelatedId = request.RelatedId,
                UserId = request.UserId,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync(cancellationToken);

            return notification.NotificationId;
        }
    }
}