using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BeerRemovedFromMenuDomainEvent : DomainEvent
{
    public BeerRemovedFromMenuDomainEvent(Guid breweryId, Guid beerId)
    {
        BreweryId = breweryId;
        BeerId = beerId;
    }

    public Guid BreweryId { get; init; }
    public Guid BeerId { get; init; }
}