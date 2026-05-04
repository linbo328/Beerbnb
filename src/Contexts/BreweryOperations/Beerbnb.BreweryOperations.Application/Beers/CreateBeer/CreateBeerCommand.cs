using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Beers.CreateBeer;

public sealed record CreateBeerCommand(
    string Name,
    BeerStyle Style,
    BeerOrigin Origin,
    string? Brewery,
    decimal Abv,
    int Ibu,
    string Description)
    : ICommand<BeerId>;