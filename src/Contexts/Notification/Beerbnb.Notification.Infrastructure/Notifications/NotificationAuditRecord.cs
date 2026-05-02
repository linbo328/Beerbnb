namespace Beerbnb.Notification.Infrastructure.Notifications;

internal sealed class NotificationAuditRecord
{
    public Guid Id { get; set; }
    public Guid IntegrationEventId { get; set; }
    public Guid ReservationId { get; set; }
    public string NotificationType { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public DateTime CreatedOnUtc { get; set; }
}
