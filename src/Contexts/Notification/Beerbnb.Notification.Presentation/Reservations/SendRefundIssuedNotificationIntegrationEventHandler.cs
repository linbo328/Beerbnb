using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendRefundIssuedNotificationIntegrationEventHandler(
    ILogger<SendRefundIssuedNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<RefundIssuedIntegrationEvent>
{
    public override Task Handle(
        RefundIssuedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Refund issued notification queued. ReservationId: {ReservationId}, Amount: {Amount}",
            integrationEvent.ReservationId,
            integrationEvent.Amount);

        return Task.CompletedTask;
    }
}
