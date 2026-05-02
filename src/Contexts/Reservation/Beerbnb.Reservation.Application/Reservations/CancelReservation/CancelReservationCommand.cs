using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.CancelReservation;

public sealed record CancelReservationCommand(Guid ReservationId, Guid? GuestId, string Reason) : ICommand;
