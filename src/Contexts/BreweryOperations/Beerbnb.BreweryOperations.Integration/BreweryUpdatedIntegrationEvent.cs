using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BreweryUpdatedIntegrationEvent : IntegrationEvent
{
    public BreweryUpdatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid breweryId)
        : base(id, occurredOnUtc)
    {
        BreweryId = breweryId;
    }

    public Guid BreweryId { get; init; }
}