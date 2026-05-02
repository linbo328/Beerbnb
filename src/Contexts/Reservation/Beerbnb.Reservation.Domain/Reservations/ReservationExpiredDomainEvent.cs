using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class ReservationExpiredDomainEvent : DomainEvent
{
    public ReservationExpiredDomainEvent(Guid reservationId, Guid listingId, Guid guestId, string reason)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        Reason = reason;
    }

    public Guid ReservationId { get; }
    public Guid ListingId { get; }
    public Guid GuestId { get; }
    public string Reason { get; }
}
