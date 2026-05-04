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

public sealed class BookingConfirmedDomainEvent : DomainEvent
{
    public BookingConfirmedDomainEvent(Guid bookingId, Guid listingId, DateTime checkIn, DateTime checkOut)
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

public sealed class BookingCompletedDomainEvent : DomainEvent
{
    public BookingCompletedDomainEvent(Guid bookingId, Guid customerId, Guid listingId)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        ListingId = listingId;
    }

    public Guid BookingId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid ListingId { get; init; }
}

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