using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Listings.DeactivateBnbListing;

public sealed record DeactivateBnbListingCommand(Guid ListingId) : ICommand;