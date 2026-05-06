using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

internal sealed class BeerAddedToMenuDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BeerAddedToMenuDomainEvent>
{
    public override async Task Handle(
        BeerAddedToMenuDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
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
