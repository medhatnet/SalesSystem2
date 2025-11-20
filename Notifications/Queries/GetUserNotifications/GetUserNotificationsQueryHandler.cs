using MediatR;
using Microsoft.EntityFrameworkCore;
using SalesSystem.Application.Features.Notifications.DTOs;
using SalesSystem.Application.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace SalesSystem.Application.Features.Notifications.Queries.GetUserNotifications
{
    public class GetUserNotificationsQueryHandler : IRequestHandler<GetUserNotificationsQuery, List<NotificationDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetUserNotificationsQueryHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
        {
            var query = _context.Notifications
                .Where(n => n.IsActive && (n.UserId == null || n.UserId == request.UserId))
                .AsQueryable();

            if (request.UnreadOnly.GetValueOrDefault())
            {
                query = query.Where(n => !n.IsRead);
            }

            if (!string.IsNullOrEmpty(request.NotificationType))
            {
                query = query.Where(n => n.NotificationType == request.NotificationType);
            }

            var pageNumber = request.PageNumber ?? 1;
            var pageSize = request.PageSize ?? 20;
            var skip = (pageNumber - 1) * pageSize;

            var notifications = await query
                .OrderByDescending(n => n.CreatedAt)
                .Skip(skip)
                .Take(pageSize)
                .Select(n => new NotificationDto
                {
                    NotificationId = n.NotificationId,
                    Title = n.Title,
                    Message = n.Message,
                    NotificationType = n.NotificationType,
                    RelatedId = n.RelatedId,
                    IsRead = n.IsRead,
                    IsActive = n.IsActive,
                    CreatedAt = n.CreatedAt,
                    ReadAt = n.ReadAt,
                    UserId = n.UserId
                })
                .AsNoTracking().ToListAsync(cancellationToken);

            return notifications;
        }
    }
}