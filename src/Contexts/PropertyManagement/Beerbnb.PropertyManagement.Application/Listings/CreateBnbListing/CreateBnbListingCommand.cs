using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.CreateBnbListing;

public sealed record CreateBnbListingCommand(
    Guid SiteId,
    string Name,
    string Description,
    int MaxGuests,
    int BedroomCount,
    int BathroomCount,
    decimal BasePriceAmount,
    string BasePriceCurrency,
    decimal CleaningFeeAmount,
    string CleaningFeeCurrency,
    int CheckInHour,
    int CheckInMinute,
    int CheckOutHour,
    int CheckOutMinute,
    int CancellationPolicy) : ICommand<ListingId>;
