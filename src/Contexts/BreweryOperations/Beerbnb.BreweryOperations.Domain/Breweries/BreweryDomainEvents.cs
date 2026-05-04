using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BreweryCreatedDomainEvent : DomainEvent
{
    public BreweryCreatedDomainEvent(Guid breweryId, Guid siteId)
    {
        BreweryId = breweryId;
        SiteId = siteId;
    }

    public Guid BreweryId { get; init; }
    public Guid SiteId { get; init; }
}

public sealed class BreweryUpdatedDomainEvent : DomainEvent
{
    public BreweryUpdatedDomainEvent(Guid breweryId)
    {
        BreweryId = breweryId;
    }

    public Guid BreweryId { get; init; }
}

public sealed class BeerAddedToMenuDomainEvent : DomainEvent
{
    public BeerAddedToMenuDomainEvent(Guid breweryId, Guid beerId, PourSize pourSize, Money pourPrice)
    {
        BreweryId = breweryId;
        BeerId = beerId;
        PourSize = pourSize;
        PourPrice = pourPrice;
    }

    public Guid BreweryId { get; init; }
    public Guid BeerId { get; init; }
    public PourSize PourSize { get; init; }
    public Money PourPrice { get; init; }
}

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