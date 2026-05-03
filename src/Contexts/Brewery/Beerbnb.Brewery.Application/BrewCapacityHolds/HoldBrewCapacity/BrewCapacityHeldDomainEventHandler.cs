using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.HoldBrewCapacity;

internal sealed class BrewCapacityHeldDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BrewCapacityHeldDomainEvent>
{
    public override async Task Handle(BrewCapacityHeldDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BrewCapacityHeldIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
