using Declaration.Domain.Enums;

namespace Declaration.Application.DTOs
{
    public class CreateNotificationDto
    {
        public int DeclarationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationPriority Priority { get; set; }
        public NotificationChannel Channel { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }

    public class NotificationDto
    {
        public int Id { get; set; }
        public int DeclarationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationPriority Priority { get; set; }
        public NotificationStatus Status { get; set; }
        public NotificationChannel Channel { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? ResolvedBy { get; set; }
    }
}
