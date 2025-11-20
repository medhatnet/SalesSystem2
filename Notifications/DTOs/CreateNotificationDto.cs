// Domain/DTOs/CreateNotificationDto.cs
namespace SalesSystem.Domain.DTOs
{
    public class CreateNotificationDto
    {
        public string? Title { get; set; }
        public string? Message { get; set; }
        public string? Type { get; set; }
        public int? UserId { get; set; }
        public string? RelatedEntity { get; set; }
        public int? RelatedEntityId { get; set; }
    }
}