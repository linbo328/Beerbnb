using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;

public sealed record CreateBreweryCommand(
    Guid SiteId,
    string Name,
    string Description,
    TimeRange TastingRoomHours)
    : ICommand<BreweryId>;