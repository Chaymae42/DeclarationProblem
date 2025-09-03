using Declaration.Domain.Enums;

namespace Declaration.Domain.Entities
{
    public class Notification
    {
        public int Id { get; set; }
        public int DeclarationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public NotificationPriority Priority { get; set; }
        public NotificationStatus Status { get; set; }
        public NotificationChannel Channel { get; set; }
        public string RecipientEmail { get; set; } = string.Empty;
        public string RecipientPhone { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? SentAt { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string? ResolvedBy { get; set; }

        // Navigation
        public DeclarationEntity? Declaration { get; set; } // assure-toi que ton entité Declaration existe bien
    }
}

namespace Declaration.Domain.Enums
{
    public enum NotificationPriority { Low = 1, Medium = 2, High = 3, Critical = 4 }
    public enum NotificationStatus { Pending = 1, Sent = 2, Delivered = 3, Read = 4, Resolved = 5, Failed = 6 }
    public enum NotificationChannel { Email = 1, SMS = 2, Push = 3, TV = 4, All = 5 }
}
