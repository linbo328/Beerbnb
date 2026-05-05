using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

internal sealed class BeerAddedToMenuDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BeerAddedToMenuDomainEvent>
{
    public override async Task Handle(
        BeerAddedToMenuDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BeerAddedToBreweryIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.BeerId,
                (int)domainEvent.PourSize,
                domainEvent.PourPrice.Amount,
                domainEvent.PourPrice.Currency.Code),
            cancellationToken);
    }
}