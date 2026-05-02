using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Reservation.Application.Reservations.PublishIntegrationEvents;

internal sealed class ReservationPendingPaymentDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReservationPendingPaymentDomainEvent>
{
    public override async Task Handle(
        ReservationPendingPaymentDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReservationPendingPaymentIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.ListingId,
                domainEvent.GuestId,
                domainEvent.Amount),
            cancellationToken);
    }
}
