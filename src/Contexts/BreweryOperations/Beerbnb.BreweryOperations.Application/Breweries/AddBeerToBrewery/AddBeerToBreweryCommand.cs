using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

public sealed record AddBeerToBreweryCommand(
    Guid BreweryId,
    Guid BeerId,
    PourSize PourSize,
    Money PourPrice)
    : ICommand;
