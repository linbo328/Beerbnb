using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.ReleaseBrewCapacityHold;

public sealed record ReleaseBrewCapacityHoldCommand(Guid ReservationId) : ICommand;