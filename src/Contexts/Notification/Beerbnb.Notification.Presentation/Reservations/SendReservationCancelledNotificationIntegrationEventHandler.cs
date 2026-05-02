using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendReservationCancelledNotificationIntegrationEventHandler(
    ILogger<SendReservationCancelledNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<ReservationCancelledIntegrationEvent>
{
    public override Task Handle(
        ReservationCancelledIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Reservation cancelled notification queued. ReservationId: {ReservationId}, Reason: {Reason}",
            integrationEvent.ReservationId,
            integrationEvent.Reason);

        return Task.CompletedTask;
    }
}
