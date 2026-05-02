using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.MarkInventoryHeld;

public sealed record MarkInventoryHeldCommand(Guid ReservationId, Guid HoldId) : ICommand;
