using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.RejectBrewCapacityHold;

public sealed record RejectBrewCapacityHoldCommand(Guid ReservationId, string RejectReason) : ICommand;