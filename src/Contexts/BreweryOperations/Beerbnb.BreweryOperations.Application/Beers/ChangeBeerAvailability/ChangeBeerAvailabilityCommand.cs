using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Beers.ChangeBeerAvailability;

public sealed record ChangeBeerAvailabilityCommand(
    Guid BeerId,
    AvailabilityStatus NewStatus)
    : ICommand;