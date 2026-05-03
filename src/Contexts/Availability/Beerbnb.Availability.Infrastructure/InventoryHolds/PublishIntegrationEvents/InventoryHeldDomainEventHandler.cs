using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds.PublishIntegrationEvents;

internal sealed class InventoryHeldDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<InventoryHeldDomainEvent>
{
    public override async Task Handle(InventoryHeldDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new InventoryHeldIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
