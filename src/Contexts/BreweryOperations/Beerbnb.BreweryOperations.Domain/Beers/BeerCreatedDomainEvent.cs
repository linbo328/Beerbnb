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
    public string Name { get; init; } = string.Empty;    public BeerStyle Style { get; init; }
}