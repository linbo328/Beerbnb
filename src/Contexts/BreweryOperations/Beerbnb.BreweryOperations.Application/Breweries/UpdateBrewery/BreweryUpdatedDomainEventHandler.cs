using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdateBrewery;

internal sealed class BreweryUpdatedDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BreweryUpdatedDomainEvent>
{
    public override async Task Handle(
        BreweryUpdatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BreweryUpdatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId),
            cancellationToken);
    }
}