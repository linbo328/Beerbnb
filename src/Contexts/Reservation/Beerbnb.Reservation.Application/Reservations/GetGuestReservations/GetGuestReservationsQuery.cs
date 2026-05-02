using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.GetGuestReservations;

public sealed record GetGuestReservationsQuery(
    Guid GuestId,
    string? Status,
    DateOnly? From,
    DateOnly? To,
    int? Limit) : IQuery<IReadOnlyList<GuestReservationResponse>>;
