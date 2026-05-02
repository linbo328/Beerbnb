using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Reservation.Application.Reservations.PublishIntegrationEvents;

internal sealed class ReservationExpiredDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReservationExpiredDomainEvent>
{
    public override async Task Handle(
        ReservationExpiredDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReservationExpiredIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.ListingId,
                domainEvent.GuestId,
                domainEvent.Reason),
            cancellationToken);
    }
}
