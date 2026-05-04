using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;

public sealed record RemoveBeerFromBreweryCommand(
    BreweryId BreweryId,
    BeerId BeerId)
    : ICommand;