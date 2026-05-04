using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class BeerOffering : Entity<Guid>
{
    private BeerOffering()
    {
    }

    public BreweryId BreweryId { get; private set; } = null!;
    public BeerId BeerId { get; private set; } = null!;
    public Beer Beer { get; private set; } = null!;
    public PourSize PourSize { get; private set; }
    public Money PourPrice { get; private set; } = null!;

    public static BeerOffering Create(BreweryId breweryId, Beer beer, PourSize pourSize, Money pourPrice)
    {
        return new BeerOffering
        {
            Id = Guid.NewGuid(),
            BreweryId = breweryId,
            BeerId = beer.Id,
            Beer = beer,
            PourSize = pourSize,
            PourPrice = pourPrice
        };
    }
}