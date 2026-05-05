namespace Beerbnb.BreweryOperations.Domain.Beers;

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