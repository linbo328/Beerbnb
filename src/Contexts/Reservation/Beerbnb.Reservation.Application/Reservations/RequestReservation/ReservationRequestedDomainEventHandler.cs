using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Reservation.Application.Reservations.RequestReservation;

internal sealed class ReservationRequestedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReservationRequestedDomainEvent>
{
    public override async Task Handle(
        ReservationRequestedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReservationRequestedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.ListingId,
                domainEvent.GuestId,
                domainEvent.CheckIn,
                domainEvent.CheckOut,
                domainEvent.GuestCount,
                domainEvent.Amount,
                domainEvent.BrewSelectionRequired),
            cancellationToken);
    }
}
