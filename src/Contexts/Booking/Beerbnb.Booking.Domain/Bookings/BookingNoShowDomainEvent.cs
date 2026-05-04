using Beerbnb.Common.Domain;

namespace Beerbnb.Booking.Domain.Bookings;

public sealed class BookingNoShowDomainEvent : DomainEvent
{
    public BookingNoShowDomainEvent(Guid bookingId, Guid customerId, Guid listingId)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        ListingId = listingId;
    }

    public Guid BookingId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid ListingId { get; init; }
}