using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Booking.Integration;

public sealed class BookingCancelledIntegrationEvent : IntegrationEvent
{
    public BookingCancelledIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid bookingId,
        Guid listingId,
        DateTime checkIn,
        DateTime checkOut)
        : base(id, occurredOnUtc)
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