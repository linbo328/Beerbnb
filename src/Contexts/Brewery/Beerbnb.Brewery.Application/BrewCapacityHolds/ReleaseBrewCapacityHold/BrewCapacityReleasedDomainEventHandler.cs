using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.ReleaseBrewCapacityHold;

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
