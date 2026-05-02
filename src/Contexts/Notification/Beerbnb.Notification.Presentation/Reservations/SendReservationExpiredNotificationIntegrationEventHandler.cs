using Beerbnb.Common.Application.EventBus;
using Beerbnb.Notification.Application.Abstractions.Notifications;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendReservationExpiredNotificationIntegrationEventHandler(
    INotificationAuditStore notificationAuditStore,
    ILogger<SendReservationExpiredNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<ReservationExpiredIntegrationEvent>
{
    public override async Task Handle(
        ReservationExpiredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await notificationAuditStore.RecordAsync(
            integrationEvent.Id,
            integrationEvent.ReservationId,
            "ReservationExpired",
            $"reason={integrationEvent.Reason}",
            cancellationToken);

        logger.LogInformation(
            "Reservation expired notification queued. ReservationId: {ReservationId}, Reason: {Reason}",
            integrationEvent.ReservationId,
            integrationEvent.Reason);
    }
}
