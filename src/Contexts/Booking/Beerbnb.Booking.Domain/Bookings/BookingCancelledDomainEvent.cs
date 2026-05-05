using Beerbnb.Common.Domain;

namespace Beerbnb.Booking.Domain.Bookings;

public sealed class BookingCancelledDomainEvent : DomainEvent
{
    public BookingCancelledDomainEvent(Guid bookingId, Guid listingId, DateTime checkIn, DateTime checkOut)
    {
        BookingId = bookingId;
        ListingId = listingId;
        CheckIn = checkIn;
        CheckOut = checkOut;
    }

    public Guid BookingId { get; init; }
    public Guid ListingId { get; init; }
    public DateTime CheckIn { get; init; }
    public DateTime CheckOut { get; init; }
}