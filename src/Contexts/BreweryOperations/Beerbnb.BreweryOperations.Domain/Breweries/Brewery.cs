using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Domain.Breweries;

public sealed class Brewery : AggregateRoot<BreweryId>
{
    private readonly List<BeerOffering> _beerOfferings = [];

    private Brewery()
    {
    }

    public Guid SiteId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public TimeRange TastingRoomHours { get; private set; } = null!;

    public IReadOnlyCollection<BeerOffering> BeerOfferings => _beerOfferings.AsReadOnly();

    public static Brewery Create(Guid siteId, string name, string description, TimeRange tastingRoomHours)
    {
        var brewery = new Brewery
        {
            Id = new BreweryId(Guid.NewGuid()),
            SiteId = siteId,
            Name = name,
            Description = description,
            TastingRoomHours = tastingRoomHours
        };

        brewery.Raise(new BreweryCreatedDomainEvent(brewery.Id.Value, siteId));

        return brewery;
    }

    public void Update(string name, string description, TimeRange tastingRoomHours)
    {
        Name = name;
        Description = description;
        TastingRoomHours = tastingRoomHours;

        Raise(new BreweryUpdatedDomainEvent(Id.Value));
    }

    public void AddBeer(Beer beer, PourSize pourSize, Money pourPrice)
    {
        if (_beerOfferings.Any(o => o.BeerId == beer.Id))
        {
            return;
        }

        var offering = BeerOffering.Create(Id, beer, pourSize, pourPrice);
        _beerOfferings.Add(offering);

        Raise(new BeerAddedToMenuDomainEvent(Id.Value, beer.Id.Value, pourSize, pourPrice));
    }

    public void RemoveBeer(BeerId beerId)
    {
        var offering = _beerOfferings.FirstOrDefault(o => o.BeerId == beerId);
        if (offering is null)
        {
            return;
        }

        _beerOfferings.Remove(offering);

        Raise(new BeerRemovedFromMenuDomainEvent(Id.Value, beerId.Value));
    }

    public void UpdatePourPrice(BeerId beerId, Money newPourPrice)
    {
        var offering = _beerOfferings.FirstOrDefault(o => o.BeerId == beerId);
        if (offering is null || offering.PourPrice == newPourPrice)
        {
            return;
        }

        // Recreate immutable collection by replacing the offering
        _beerOfferings.Remove(offering);
        _beerOfferings.Add(BeerOffering.Create(Id, offering.Beer, offering.PourSize, newPourPrice));
    }
}