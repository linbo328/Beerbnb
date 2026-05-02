using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Integration;
using MassTransit;

namespace Beerbnb.Brewery.Infrastructure.Consumers;

internal sealed class ReservationRequestedIntegrationEventConsumer(IEventBus eventBus)
    : IConsumer<ReservationRequestedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<ReservationRequestedIntegrationEvent> context)
    {
        ReservationRequestedIntegrationEvent message = context.Message;

        if (!message.BrewSelectionRequired)
        {
            return;
        }

        if (message.Amount < 50)
        {
            await eventBus.PublishAsync(
                new BrewCapacityRejectedIntegrationEvent(
                    Guid.NewGuid(),
                    DateTime.UtcNow,
                    message.ReservationId,
                    "brew_unavailable"));
            return;
        }

        await eventBus.PublishAsync(
            new BrewCapacityHeldIntegrationEvent(
                Guid.NewGuid(),
                DateTime.UtcNow,
                message.ReservationId,
                Guid.NewGuid()));
    }
}
