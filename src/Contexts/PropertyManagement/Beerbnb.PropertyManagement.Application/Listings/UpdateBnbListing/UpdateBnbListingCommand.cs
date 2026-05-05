using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;

public sealed record UpdateBnbListingCommand(
    Guid ListingId,
    string Name,
    string Description,
    int MaxGuests,
    int BedroomCount,
    int BathroomCount,
    string CheckInTime,
    string CheckOutTime,
    int CancellationPolicy) : ICommand;