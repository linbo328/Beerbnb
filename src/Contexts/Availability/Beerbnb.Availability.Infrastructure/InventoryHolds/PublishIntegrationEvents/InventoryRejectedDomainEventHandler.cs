using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Availability.Infrastructure.InventoryHolds.PublishIntegrationEvents;

internal sealed class InventoryRejectedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<InventoryRejectedDomainEvent>
{
    public override async Task Handle(InventoryRejectedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new InventoryRejectedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.Reason),
            cancellationToken);
    }
}
