using System;

namespace SalesSystem.Application.Features.Notifications.DTOs
{
    public class NotificationDto
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; } // Info, Warning, Success, Error
        public int? UserId { get; set; }
        public string? UserName { get; set; }
        public bool IsRead { get; set; }
        public string? RelatedEntity { get; set; } // Invoice, Product, Customer, etc.
        public int? RelatedEntityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public int NotificationId { get; internal set; }
        public string NotificationType { get; internal set; }
        public int? RelatedId { get; internal set; }
        public bool IsActive { get; internal set; }
    }

    public class CreateNotificationRequest
    {
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public int? RelatedId { get; set; }
        public int? UserId { get; set; }
    }

    public class NotificationStatsDto
    {
        public int TotalNotifications { get; set; }
        public int UnreadCount { get; set; }
        public int StockAlerts { get; set; }
        public int SystemAlerts { get; set; }
        public int InvoiceAlerts { get; set; }
    }
}