using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;

internal sealed class BreweryCreatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BreweryCreatedDomainEvent>
{
    public override async Task Handle(
        BreweryCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BreweryCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.BreweryId,
                domainEvent.Name,
                domainEvent.Description),
            cancellationToken);
    }
}
