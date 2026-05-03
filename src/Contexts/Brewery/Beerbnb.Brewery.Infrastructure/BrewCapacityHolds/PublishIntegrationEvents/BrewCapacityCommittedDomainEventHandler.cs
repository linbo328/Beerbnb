using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds.PublishIntegrationEvents;

internal sealed class BrewCapacityCommittedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BrewCapacityCommittedDomainEvent>
{
    public override async Task Handle(BrewCapacityCommittedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BrewCapacityCommittedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.HoldId),
            cancellationToken);
    }
}
