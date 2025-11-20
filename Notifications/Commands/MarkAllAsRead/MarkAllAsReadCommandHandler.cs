using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Notifications.Commands.MarkAllAsRead
{
    public class MarkAllAsReadCommandHandler : IRequestHandler<MarkAllAsReadCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public MarkAllAsReadCommandHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(MarkAllAsReadCommand request, CancellationToken cancellationToken)
        {
            var query = _context.Notifications
                .Where(n => n.IsActive && !n.IsRead &&
                           (n.UserId == null || n.UserId == request.UserId));

            if (!string.IsNullOrEmpty(request.NotificationType))
            {
                query = query.Where(n => n.NotificationType == request.NotificationType);
            }

            var unreadNotifications = await query.AsNoTracking().ToListAsync(cancellationToken);

            foreach (var notification in unreadNotifications)
            {
                notification.IsRead = true;
                notification.ReadAt = DateTime.Now;
            }

            if (unreadNotifications.Any())
            {
                _context.Notifications.UpdateRange(unreadNotifications);
                await _context.SaveChangesAsync(cancellationToken);
            }

            return Unit.Value;
        }
    }
}