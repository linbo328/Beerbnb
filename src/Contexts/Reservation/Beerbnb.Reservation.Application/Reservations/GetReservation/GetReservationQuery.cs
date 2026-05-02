using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.GetReservation;

public sealed record GetReservationQuery(Guid ReservationId) : IQuery<ReservationResponse>;
