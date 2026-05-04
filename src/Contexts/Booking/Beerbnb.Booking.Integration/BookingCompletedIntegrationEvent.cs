using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Booking.Integration;

public sealed class BookingCompletedIntegrationEvent : IntegrationEvent
{
    public BookingCompletedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid bookingId,
        Guid customerId,
        Guid listingId)
        : base(id, occurredOnUtc)
    {
        BookingId = bookingId;
        CustomerId = customerId;
        ListingId = listingId;
    }

    public Guid BookingId { get; init; }
    public Guid CustomerId { get; init; }
    public Guid ListingId { get; init; }
}