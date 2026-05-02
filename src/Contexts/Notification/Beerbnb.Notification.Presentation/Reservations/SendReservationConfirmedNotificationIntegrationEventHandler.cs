using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendReservationConfirmedNotificationIntegrationEventHandler(
    ILogger<SendReservationConfirmedNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<ReservationConfirmedIntegrationEvent>
{
    public override Task Handle(
        ReservationConfirmedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Reservation confirmed notification queued. ReservationId: {ReservationId}, GuestId: {GuestId}",
            integrationEvent.ReservationId,
            integrationEvent.GuestId);

        return Task.CompletedTask;
    }
}
