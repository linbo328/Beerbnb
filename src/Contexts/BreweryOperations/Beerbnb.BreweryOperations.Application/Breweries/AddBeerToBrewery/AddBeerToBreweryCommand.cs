using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

public sealed record AddBeerToBreweryCommand(
    BreweryId BreweryId,
    BeerId BeerId,
    PourSize PourSize,
    Money PourPrice)
    : ICommand;