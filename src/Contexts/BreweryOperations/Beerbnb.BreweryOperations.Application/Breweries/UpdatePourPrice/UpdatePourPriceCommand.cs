using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdatePourPrice;

public sealed record UpdatePourPriceCommand(
    Guid BreweryId,
    Guid BeerId,
    Money NewPourPrice)
    : ICommand;
