using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.PropertyManagement.Integration;

public sealed class BnbListingUpdatedIntegrationEvent : IntegrationEvent
{
    public BnbListingUpdatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid listingId,
        Guid siteId,
        string name,
        string description,
        int maxGuests,
        int bedroomCount,
        int bathroomCount,
        TimeSpan checkInTime,
        TimeSpan checkOutTime,
        int cancellationPolicy)
        : base(id, occurredOnUtc)
    {
        ListingId = listingId;
        SiteId = siteId;
        Name = name;
        Description = description;
        MaxGuests = maxGuests;
        BedroomCount = bedroomCount;
        BathroomCount = bathroomCount;
        CheckInTime = checkInTime;
        CheckOutTime = checkOutTime;
        CancellationPolicy = cancellationPolicy;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
    public string Name { get; init; } = string.Empty;    public string Description { get; init; } = string.Empty;    public int MaxGuests { get; init; }
    public int BedroomCount { get; init; }
    public int BathroomCount { get; init; }
    public TimeSpan CheckInTime { get; init; }
    public TimeSpan CheckOutTime { get; init; }
    public int CancellationPolicy { get; init; }
}