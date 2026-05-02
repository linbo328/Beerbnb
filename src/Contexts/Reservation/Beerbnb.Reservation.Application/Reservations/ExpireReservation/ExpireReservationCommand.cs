using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.ExpireReservation;

public sealed record ExpireReservationCommand(Guid ReservationId, string Reason) : ICommand;
