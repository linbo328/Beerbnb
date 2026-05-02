using Beerbnb.Common.Application.EventBus;
using Beerbnb.Notification.Application.Abstractions.Notifications;
using Beerbnb.Reservation.Integration;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Notification.Presentation.Reservations;

internal sealed class SendRefundIssuedNotificationIntegrationEventHandler(
    INotificationAuditStore notificationAuditStore,
    ILogger<SendRefundIssuedNotificationIntegrationEventHandler> logger)
    : IntegrationEventHandler<RefundIssuedIntegrationEvent>
{
    public override async Task Handle(
        RefundIssuedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await notificationAuditStore.RecordAsync(
            integrationEvent.Id,
            integrationEvent.ReservationId,
            "RefundIssued",
            $"amount={integrationEvent.Amount}",
            cancellationToken);

        logger.LogInformation(
            "Refund issued notification queued. ReservationId: {ReservationId}, Amount: {Amount}",
            integrationEvent.ReservationId,
            integrationEvent.Amount);
    }
}
