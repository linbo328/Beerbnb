using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;

namespace Beerbnb.Availability.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(IEventBus eventBus)
    : IConsumer<ReservationRequestedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationRequestedIntegrationEvent> context)
    {
        ReservationRequestedIntegrationEvent message = context.Message;

        if (message.GuestCount > 10)
        {
            await eventBus.PublishAsync(
                new InventoryRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "inventory_unavailable"));
            return;
        }

        await eventBus.PublishAsync(
            new InventoryHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                Guid.NewGuid()));
    }
}
