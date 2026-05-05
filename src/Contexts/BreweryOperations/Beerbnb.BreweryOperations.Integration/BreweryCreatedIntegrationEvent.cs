using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Integration;

public sealed class BreweryCreatedIntegrationEvent : IntegrationEvent
{
    public BreweryCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid breweryId,
        Guid siteId)
        : base(id, occurredOnUtc)
    {
        BreweryId = breweryId;
        SiteId = siteId;
    }

    public Guid BreweryId { get; init; }
    public Guid SiteId { get; init; }
}