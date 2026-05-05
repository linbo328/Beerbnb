using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BeerRemovedFromBreweryIntegrationEvent : IntegrationEvent
{
    public BeerRemovedFromBreweryIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid breweryId,
        Guid beerId)
        : base(id, occurredOnUtc)
    {
        BreweryId = breweryId;
        BeerId = beerId;
    }

    public Guid BreweryId { get; init; }
    public Guid BeerId { get; init; }
}