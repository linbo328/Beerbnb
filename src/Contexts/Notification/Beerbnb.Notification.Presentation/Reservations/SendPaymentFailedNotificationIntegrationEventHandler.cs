using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendPaymentFailedNotificationIntegrationEventHandler(
    ILogger<SendPaymentFailedNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<PaymentFailedIntegrationEvent>
{
    public override Task Handle(
        PaymentFailedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Payment failed notification queued. ReservationId: {ReservationId}, Reason: {Reason}",
            integrationEvent.ReservationId,
            integrationEvent.Reason);

        return Task.CompletedTask;
    }
}
