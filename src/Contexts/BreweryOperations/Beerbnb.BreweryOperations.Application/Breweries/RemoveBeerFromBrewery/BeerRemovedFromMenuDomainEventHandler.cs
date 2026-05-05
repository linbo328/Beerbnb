using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;

internal sealed class BeerRemovedFromMenuDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BeerRemovedFromMenuDomainEvent>
{
    public override async Task Handle(
        BeerRemovedFromMenuDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BeerRemovedFromBreweryIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.BeerId),
            cancellationToken);
    }
}