using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Domain.Beers;

public sealed class Beer : AggregateRoot<BeerId>
{
    private Beer()
    {
    }

    public string Name { get; private set; } = string.Empty;
    public BeerStyle Style { get; private set; }
    public BeerOrigin Origin { get; private set; }
    public string? Brewery { get; private set; }
    public decimal Abv { get; private set; }
    public int Ibu { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public AvailabilityStatus Status { get; private set; }

    public static Beer Create(
        string name,
        BeerStyle style,
        BeerOrigin origin,
        string? brewery,
        decimal abv,
        int ibu,
        string description)
    {
        var beer = new Beer
        {
            Id = new BeerId(Guid.NewGuid()),
            Name = name,
            Style = style,
            Origin = origin,
            Brewery = brewery,
            Abv = abv,
            Ibu = ibu,
            Description = description,
            Status = AvailabilityStatus.Available
        };

        beer.Raise(new BeerCreatedDomainEvent(beer.Id.Value, name, style));

        return beer;
    }

    public void ChangeAvailability(AvailabilityStatus newStatus)
    {
        if (Status == newStatus)
        {
            return;
        }

        Status = newStatus;

        Raise(new BeerAvailabilityChangedDomainEvent(Id.Value, Status));
    }

    public void Update(string name, BeerStyle style, decimal abv, int ibu, string description)
    {
        Name = name;
        Style = style;
        Abv = abv;
        Ibu = ibu;
        Description = description;
    }
}