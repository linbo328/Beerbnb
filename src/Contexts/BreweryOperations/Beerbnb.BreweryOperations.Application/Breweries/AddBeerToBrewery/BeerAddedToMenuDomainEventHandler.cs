using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

public static class BeerAddedToMenuDomainEventHandler
{
    public static async Task Handle(
        BeerAddedToMenuDomainEvent domainEvent,
        IEventBus bus,
        CancellationToken cancellationToken)
    {
        await bus.PublishAsync(
            new BeerAddedToBreweryIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.BeerId,
                domainEvent.BeerName,
                domainEvent.BeerStyle,
                (int)domainEvent.PourSize,
                domainEvent.PourPrice.Amount,
                domainEvent.PourPrice.Currency.Code),
            cancellationToken);
    }
}
