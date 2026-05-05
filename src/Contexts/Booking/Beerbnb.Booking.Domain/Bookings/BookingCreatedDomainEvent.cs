using Beerbnb.Common.Domain;

namespace Beerbnb.Booking.Domain.Bookings;

public sealed class BookingCreatedDomainEvent : DomainEvent
{
    public BookingCreatedDomainEvent(
        Guid bookingId, Guid customerId, Guid listingId, Guid siteId,
        DateTime checkIn, DateTime checkOut)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        ListingId = listingId;
        SiteId = siteId;
        CheckIn = checkIn;
        CheckOut = checkOut;
    }

    public Guid BookingId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid ListingId { get; init; }
    public Guid SiteId { get; init; }
    public DateTime CheckIn { get; init; }
    public DateTime CheckOut { get; init; }
}