using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BeerAvailabilityChangedIntegrationEvent : IntegrationEvent
{
    public BeerAvailabilityChangedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid beerId,
        int newStatus)
        : base(id, occurredOnUtc)
    {
        BeerId = beerId;
        NewStatus = newStatus;
    }

    public Guid BeerId { get; init; }
    public int NewStatus { get; init; }
}