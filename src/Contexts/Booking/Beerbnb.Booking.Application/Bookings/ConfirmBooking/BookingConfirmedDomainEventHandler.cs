using Beerbnb.Booking.Domain.Bookings;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Booking.Integration;

namespace Beerbnb.Booking.Application.Bookings.ConfirmBooking;

internal sealed class BookingConfirmedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BookingConfirmedDomainEvent>
{
    public override async Task Handle(
        BookingConfirmedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BookingConfirmedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BookingId,
                domainEvent.ListingId,
                domainEvent.CheckIn,
                domainEvent.CheckOut),
            cancellationToken);
    }
}