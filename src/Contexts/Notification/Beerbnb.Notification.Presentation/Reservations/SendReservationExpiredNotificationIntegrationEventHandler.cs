using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendReservationExpiredNotificationIntegrationEventHandler(
    ILogger<SendReservationExpiredNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<ReservationExpiredIntegrationEvent>
{
    public override Task Handle(
        ReservationExpiredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Reservation expired notification queued. ReservationId: {ReservationId}, Reason: {Reason}",
            integrationEvent.ReservationId,
            integrationEvent.Reason);

        return Task.CompletedTask;
    }
}
