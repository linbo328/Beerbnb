using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.CommitBrewCapacityHold;

internal sealed class BrewCapacityCommittedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BrewCapacityCommittedDomainEvent>
{
    public override async Task Handle(BrewCapacityCommittedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BrewCapacityCommittedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
