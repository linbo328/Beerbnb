using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.PropertyManagement.Integration;

public sealed class BnbListingCreatedIntegrationEvent : IntegrationEvent
{
    public BnbListingCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid listingId,
        Guid siteId,
        string name,
        string description,
        int maxGuests,
        int bedroomCount,
        int bathroomCount,
        decimal basePriceAmount,
        string basePriceCurrency,
        decimal cleaningFeeAmount,
        string cleaningFeeCurrency,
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
        BasePriceAmount = basePriceAmount;
        BasePriceCurrency = basePriceCurrency;
        CleaningFeeAmount = cleaningFeeAmount;
        CleaningFeeCurrency = cleaningFeeCurrency;
        CheckInTime = checkInTime;
        CheckOutTime = checkOutTime;
        CancellationPolicy = cancellationPolicy;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
    public string Name { get; init; } = string.Empty;    public string Description { get; init; } = string.Empty;    public int MaxGuests { get; init; }
    public int BedroomCount { get; init; }
    public int BathroomCount { get; init; }
    public decimal BasePriceAmount { get; init; }
    public string BasePriceCurrency { get; init; } = string.Empty;    public decimal CleaningFeeAmount { get; init; }
    public string CleaningFeeCurrency { get; init; } = string.Empty;    public TimeSpan CheckInTime { get; init; }
    public TimeSpan CheckOutTime { get; init; }
    public int CancellationPolicy { get; init; }
}