using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;
namespace SalesSystem.Application.Features.Notifications.Commands.MarkAsRead
{
    public class MarkAsReadCommandHandler : IRequestHandler<MarkAsReadCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public MarkAsReadCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
        {
            var notification = await _context.Notifications
                .AsNoTracking().FirstOrDefaultAsync(n => n.NotificationId == request.NotificationId &&
                                         (n.UserId == null || n.UserId == request.UserId),
                         cancellationToken);

            if (notification != null && !notification.IsRead)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
                _context.Notifications.Update(notification);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}