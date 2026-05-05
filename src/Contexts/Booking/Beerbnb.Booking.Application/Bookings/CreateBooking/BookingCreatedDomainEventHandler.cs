using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Booking.Integration;

namespace Beerbnb.Booking.Application.Bookings.CreateBooking;

internal sealed class BookingCreatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BookingCreatedDomainEvent>
{
    public override async Task Handle(
        BookingCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BookingCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BookingId,
                domainEvent.CustomerId,
                domainEvent.ListingId,
                domainEvent.SiteId,
                domainEvent.CheckIn,
                domainEvent.CheckOut),
            cancellationToken);
    }
}