namespace Beerbnb.Notification.Application.Abstractions.Notifications;

public interface INotificationAuditStore
{
    Task RecordAsync(
        Guid integrationEventId,
        Guid reservationId,
        string notificationType,
        string details,
        CancellationToken cancellationToken = default);
}
