using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds.PublishIntegrationEvents;

internal sealed class InventoryCommittedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<InventoryCommittedDomainEvent>
{
    public override async Task Handle(InventoryCommittedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new InventoryCommittedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
