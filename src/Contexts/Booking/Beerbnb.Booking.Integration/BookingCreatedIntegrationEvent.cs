using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Booking.Integration;

public sealed class BookingCreatedIntegrationEvent : IntegrationEvent
{
    public BookingCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid bookingId,
        Guid customerId,
        Guid listingId,
        Guid siteId,
        DateTime checkIn,
        DateTime checkOut)
        : base(id, occurredOnUtc)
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