using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds.PublishIntegrationEvents;

internal sealed class BrewCapacityReleasedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BrewCapacityReleasedDomainEvent>
{
    public override async Task Handle(BrewCapacityReleasedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BrewCapacityReleasedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
