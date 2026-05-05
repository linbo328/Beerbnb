using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Listings.ChangeBnbListingPrice;

public sealed record ChangeBnbListingPriceCommand(
    Guid ListingId,
    decimal BasePricePerNight,
    string Currency,
    decimal CleaningFee) : ICommand;