using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reservation.Application.Reservations.GetUpcomingStays;

public sealed record GetUpcomingStaysQuery(Guid GuestId, DateOnly? From, int? Limit)
    : IQuery<IReadOnlyList<UpcomingStayResponse>>;
