using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds.PublishIntegrationEvents;

internal sealed class InventoryReleasedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<InventoryReleasedDomainEvent>
{
    public override async Task Handle(InventoryReleasedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new InventoryReleasedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
