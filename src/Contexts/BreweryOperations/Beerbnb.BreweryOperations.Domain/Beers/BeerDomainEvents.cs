namespace Beerbnb.BreweryOperations.Domain.Beers;

public sealed class BeerCreatedDomainEvent : Beerbnb.Common.Domain.DomainEvent
{
    public BeerCreatedDomainEvent(Guid beerId, string name, BeerStyle style)
    {
        BeerId = beerId;
        Name = name;
        Style = style;
    }

    public Guid BeerId { get; init; }
    public string Name { get; init; }
    public BeerStyle Style { get; init; }
}

public sealed class BeerAvailabilityChangedDomainEvent : Beerbnb.Common.Domain.DomainEvent
{
    public BeerAvailabilityChangedDomainEvent(Guid beerId, AvailabilityStatus newStatus)
    {
        BeerId = beerId;
        NewStatus = newStatus;
    }

    public Guid BeerId { get; init; }
    public AvailabilityStatus NewStatus { get; init; }
}