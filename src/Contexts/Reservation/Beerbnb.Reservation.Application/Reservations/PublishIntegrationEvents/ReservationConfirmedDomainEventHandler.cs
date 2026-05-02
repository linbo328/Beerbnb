using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Reservation.Application.Reservations.PublishIntegrationEvents;

internal sealed class ReservationConfirmedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReservationConfirmedDomainEvent>
{
    public override async Task Handle(
        ReservationConfirmedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReservationConfirmedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.ListingId,
                domainEvent.GuestId,
                domainEvent.PaymentId,
                domainEvent.CapturedAmount),
            cancellationToken);
    }
}
