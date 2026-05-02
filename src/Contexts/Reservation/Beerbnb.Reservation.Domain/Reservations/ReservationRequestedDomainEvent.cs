using Beerbnb.Common.Domain;

namespace Beerbnb.Reservation.Domain.Reservations;

public sealed class ReservationRequestedDomainEvent : DomainEvent
{
    public ReservationRequestedDomainEvent(
        Guid reservationId,
        Guid listingId,
        Guid guestId,
        DateOnly checkIn,
        DateOnly checkOut,
        int guestCount,
        decimal amount,
        bool brewSelectionRequired)
    {
        ReservationId = reservationId;
        ListingId = listingId;
        GuestId = guestId;
        CheckIn = checkIn;
        CheckOut = checkOut;
        GuestCount = guestCount;
        Amount = amount;
        BrewSelectionRequired = brewSelectionRequired;
    }

    public Guid ReservationId { get; }

    public Guid ListingId { get; }

    public Guid GuestId { get; }

    public DateOnly CheckIn { get; }

    public DateOnly CheckOut { get; }

    public int GuestCount { get; }

    public decimal Amount { get; }

    public bool BrewSelectionRequired { get; }
}
