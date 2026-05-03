using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.RejectBrewCapacityHold;

internal sealed class BrewCapacityRejectedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BrewCapacityRejectedDomainEvent>
{
    public override async Task Handle(BrewCapacityRejectedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BrewCapacityRejectedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.Reason),
            cancellationToken);
    }
}
