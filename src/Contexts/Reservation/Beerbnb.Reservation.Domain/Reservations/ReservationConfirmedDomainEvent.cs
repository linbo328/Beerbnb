using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class ReservationConfirmedDomainEvent : DomainEvent
{
    public ReservationConfirmedDomainEvent(Guid reservationId, Guid listingId, Guid guestId, Guid paymentId, decimal capturedAmount)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        PaymentId = paymentId;
        CapturedAmount = capturedAmount;
    }

    public Guid ReservationId { get; }
    public Guid ListingId { get; }
    public Guid GuestId { get; }
    public Guid PaymentId { get; }
    public decimal CapturedAmount { get; }
}
