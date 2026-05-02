using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;

namespace Beerbnb.Payment.Infrastructure.Consumers;

internal sealed class ReservationPendingPaymentIntegrationEventConsumer(IEventBus eventBus)
    : IConsumer<ReservationPendingPaymentIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationPendingPaymentIntegrationEvent> context)
    {
        ReservationPendingPaymentIntegrationEvent message = context.Message;

        if (message.Amount <= 0)
        {
            await eventBus.PublishAsync(
                new PaymentFailedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "payment_failed"));
            return;
        }

        await eventBus.PublishAsync(
            new PaymentCapturedIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                Guid.NewGuid(),
                message.Amount));
    }
}
