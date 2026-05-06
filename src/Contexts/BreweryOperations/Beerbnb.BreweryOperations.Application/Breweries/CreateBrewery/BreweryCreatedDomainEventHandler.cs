using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;

public static class BreweryCreatedDomainEventHandler
{
    public static async Task Handle(
        BreweryCreatedDomainEvent domainEvent,
        IEventBus bus,
        CancellationToken cancellationToken)
    {
        await bus.PublishAsync(
            new BreweryCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.Name,
                domainEvent.Description),
            cancellationToken);
    }
}
