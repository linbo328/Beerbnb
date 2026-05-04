using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Booking.Integration;

namespace Beerbnb.Booking.Application.Bookings.CompleteBooking;

internal sealed class BookingCompletedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BookingCompletedDomainEvent>
{
    public override async Task Handle(
        BookingCompletedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BookingCompletedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BookingId,
                domainEvent.CustomerId,
                domainEvent.ListingId),
            cancellationToken);
    }
}