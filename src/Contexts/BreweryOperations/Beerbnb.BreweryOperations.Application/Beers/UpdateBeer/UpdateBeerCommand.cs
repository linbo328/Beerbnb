using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Beers.UpdateBeer;

public sealed record UpdateBeerCommand(
    BeerId BeerId,
    string Name,
    BeerStyle Style,
    decimal Abv,
    int Ibu,
    string Description)
    : ICommand;