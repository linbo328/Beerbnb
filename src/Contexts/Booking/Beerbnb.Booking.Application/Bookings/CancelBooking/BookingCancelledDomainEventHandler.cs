using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Booking.Integration;

namespace Beerbnb.Booking.Application.Bookings.CancelBooking;

internal sealed class BookingCancelledDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BookingCancelledDomainEvent>
{
    public override async Task Handle(
        BookingCancelledDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BookingCancelledIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BookingId,
                domainEvent.ListingId,
                domainEvent.CheckIn,
                domainEvent.CheckOut),
            cancellationToken);
    }
}