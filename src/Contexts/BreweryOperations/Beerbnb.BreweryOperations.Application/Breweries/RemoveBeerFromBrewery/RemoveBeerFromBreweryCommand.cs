using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;

public sealed record RemoveBeerFromBreweryCommand(
    Guid BreweryId,
    Guid BeerId)
    : ICommand;
