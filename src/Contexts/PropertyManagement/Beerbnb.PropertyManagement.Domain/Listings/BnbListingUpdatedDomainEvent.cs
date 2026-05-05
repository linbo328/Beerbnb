using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.Listings;

public sealed class BnbListingUpdatedDomainEvent : DomainEvent
{
    public BnbListingUpdatedDomainEvent(Guid listingId)
    {
        ListingId = listingId;
    }

    public Guid ListingId { get; init; }
}