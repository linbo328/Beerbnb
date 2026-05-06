using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.PropertyManagement.Integration;

public sealed class BnbListingPriceChangedIntegrationEvent : IntegrationEvent
{
    public BnbListingPriceChangedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid listingId,
        Guid siteId,
        decimal basePriceAmount,
        string basePriceCurrency,
        decimal cleaningFeeAmount,
        string cleaningFeeCurrency)
        : base(id, occurredOnUtc)
    {
        ListingId = listingId;
        SiteId = siteId;
        BasePriceAmount = basePriceAmount;
        BasePriceCurrency = basePriceCurrency;
        CleaningFeeAmount = cleaningFeeAmount;
        CleaningFeeCurrency = cleaningFeeCurrency;
    }

    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
    public decimal BasePriceAmount { get; init; }
    public string BasePriceCurrency { get; init; } = string.Empty;    public decimal CleaningFeeAmount { get; init; }
    public string CleaningFeeCurrency { get; init; } = string.Empty;}