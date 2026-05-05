using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Beers.CreateBeer;

internal sealed class BeerCreatedDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BeerCreatedDomainEvent>
{
    public override async Task Handle(
        BeerCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BeerCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BeerId,
                domainEvent.Name,
                (int)domainEvent.Style),
            cancellationToken);
    }
}