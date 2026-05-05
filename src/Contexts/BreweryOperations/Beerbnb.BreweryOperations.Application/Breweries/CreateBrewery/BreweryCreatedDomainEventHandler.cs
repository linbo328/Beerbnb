using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;

internal sealed class BreweryCreatedDomainEventHandler(IEventBus bus)
    : DomainEventHandler<BreweryCreatedDomainEvent>
{
    public override async Task Handle(
        BreweryCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await bus.PublishAsync(
            new BreweryCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.SiteId),
            cancellationToken);
    }
}