using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Beers.ChangeBeerAvailability;

internal sealed class BeerAvailabilityChangedDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BeerAvailabilityChangedDomainEvent>
{
    public override async Task Handle(
        BeerAvailabilityChangedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BeerAvailabilityChangedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BeerId,
                (int)domainEvent.NewStatus),
            cancellationToken);
    }
}