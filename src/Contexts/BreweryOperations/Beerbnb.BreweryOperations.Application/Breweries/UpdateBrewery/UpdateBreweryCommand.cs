using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdateBrewery;

public sealed record UpdateBreweryCommand(
    BreweryId BreweryId,
    string Name,
    string Description,
    TimeRange TastingRoomHours)
    : ICommand;