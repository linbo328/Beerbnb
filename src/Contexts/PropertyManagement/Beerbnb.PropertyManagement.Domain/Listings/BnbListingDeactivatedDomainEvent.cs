using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Listings;

public sealed class BnbListingDeactivatedDomainEvent : DomainEvent
{
    public BnbListingDeactivatedDomainEvent(Guid listingId, Guid siteId)
    {
        ListingId = listingId;
        SiteId = siteId;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
}