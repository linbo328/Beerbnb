using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.HoldBrewCapacity;

public sealed record HoldBrewCapacityCommand(
    Guid ReservationId,
    Guid ListingId,
    DateOnly CheckIn,
    DateOnly CheckOut,
    decimal Amount)
    : ICommand;