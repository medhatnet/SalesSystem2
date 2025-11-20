// Domain/DTOs/UpdateNotificationDto.cs
namespace SalesSystem.Domain.DTOs
{
    public class UpdateNotificationDto
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; }
        public bool IsRead { get; set; }
    }
}