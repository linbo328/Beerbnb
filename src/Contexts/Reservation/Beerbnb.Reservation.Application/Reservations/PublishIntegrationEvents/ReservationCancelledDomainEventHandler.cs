using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Reservation.Application.Reservations.PublishIntegrationEvents;

internal sealed class ReservationCancelledDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReservationCancelledDomainEvent>
{
    public override async Task Handle(
        ReservationCancelledDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReservationCancelledIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.ListingId,
                domainEvent.GuestId,
                domainEvent.Reason),
            cancellationToken);
    }
}
