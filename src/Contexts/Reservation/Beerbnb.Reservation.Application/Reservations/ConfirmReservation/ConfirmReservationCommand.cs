using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.ConfirmReservation;

public sealed record ConfirmReservationCommand(Guid ReservationId, Guid PaymentId, decimal CapturedAmount) : ICommand;
