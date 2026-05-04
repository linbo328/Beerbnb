using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.PropertyManagement.Integration;

public sealed class BnbListingDeactivatedIntegrationEvent : IntegrationEvent
{
    public BnbListingDeactivatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid listingId,
        Guid siteId)
        : base(id, occurredOnUtc)
    {
        ListingId = listingId;
        SiteId = siteId;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
}