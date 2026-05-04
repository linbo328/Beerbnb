using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.PropertyManagement.Domain.Listings;

public sealed class BnbListingCreatedDomainEvent : DomainEvent
{
    public BnbListingCreatedDomainEvent(Guid listingId, Guid siteId)
    {
        ListingId = listingId;
        SiteId = siteId;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
}

public sealed class BnbListingUpdatedDomainEvent : DomainEvent
{
    public BnbListingUpdatedDomainEvent(Guid listingId)
    {
        ListingId = listingId;
    }

    public Guid ListingId { get; init; }
}

public sealed class BnbListingActivatedDomainEvent : DomainEvent
{
    public BnbListingActivatedDomainEvent(Guid listingId, Guid siteId)
    {
        ListingId = listingId;
        SiteId = siteId;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
}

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