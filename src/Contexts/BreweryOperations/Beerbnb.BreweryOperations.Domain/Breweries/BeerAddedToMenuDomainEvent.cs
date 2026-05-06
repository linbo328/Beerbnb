using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BeerAddedToMenuDomainEvent : DomainEvent
{
    public BeerAddedToMenuDomainEvent(Guid breweryId, Guid beerId, string beerName, string beerStyle, PourSize pourSize, Money pourPrice)
    {
        BreweryId = breweryId;
        BeerId = beerId;
        BeerName = beerName;
        BeerStyle = beerStyle;
        PourSize = pourSize;
        PourPrice = pourPrice;
    }

    public Guid BreweryId { get; init; }
    public Guid BeerId { get; init; }
    public string BeerName { get; init; }
    public string BeerStyle { get; init; }
    public PourSize PourSize { get; init; }
    public Money PourPrice { get; init; }
}