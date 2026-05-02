using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class ReservationPendingPaymentDomainEvent : DomainEvent
{
    public ReservationPendingPaymentDomainEvent(Guid reservationId, Guid listingId, Guid guestId, decimal amount)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        Amount = amount;
    }

    public Guid ReservationId { get; }
    public Guid ListingId { get; }
    public Guid GuestId { get; }
    public decimal Amount { get; }
}
