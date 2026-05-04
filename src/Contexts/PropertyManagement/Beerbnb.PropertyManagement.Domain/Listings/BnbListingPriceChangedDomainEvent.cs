using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.PropertyManagement.Domain.Listings;

public sealed class BnbListingPriceChangedDomainEvent : DomainEvent
{
    public BnbListingPriceChangedDomainEvent(
        Guid listingId,
        Guid siteId,
        Money basePricePerNight,
        Money cleaningFee)
    {
        ListingId = listingId;
        SiteId = siteId;
        BasePricePerNight = basePricePerNight;
        CleaningFee = cleaningFee;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
    public Money BasePricePerNight { get; init; }
    public Money CleaningFee { get; init; }
}