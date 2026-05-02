using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.MarkBrewCapacityHeld;

public sealed record MarkBrewCapacityHeldCommand(Guid ReservationId, Guid BrewHoldId) : ICommand;
