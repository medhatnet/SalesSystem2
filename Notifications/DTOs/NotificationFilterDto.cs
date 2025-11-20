// Domain/DTOs/NotificationFilterDto.cs
using System;

namespace SalesSystem.Domain.DTOs
{
    public class NotificationFilterDto
    {
        public int? UserId { get; set; }
        public string? Type { get; set; }
        public bool? IsRead { get; set; }
        public string? RelatedEntity { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}