using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.PropertyManagement.Application.Listings.ActivateBnbListing;

public sealed record ActivateBnbListingCommand(Guid ListingId) : ICommand;