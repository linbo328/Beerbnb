using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.CommitBrewCapacityHold;

public sealed record CommitBrewCapacityHoldCommand(Guid ReservationId) : ICommand
{
}