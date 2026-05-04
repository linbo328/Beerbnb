using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdatePourPrice;

public sealed record UpdatePourPriceCommand(
    BreweryId BreweryId,
    BeerId BeerId,
    Money NewPourPrice)
    : ICommand;