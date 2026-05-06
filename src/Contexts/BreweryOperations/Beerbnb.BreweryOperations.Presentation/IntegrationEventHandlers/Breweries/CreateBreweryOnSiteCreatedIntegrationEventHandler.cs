using Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.BreweryOperations.Presentation.IntegrationEventHandlers.Breweries;

internal sealed class CreateBreweryOnSiteCreatedIntegrationEventHandler(
    ICommandHandler<CreateBreweryCommand, Guid> handler)
    : IntegrationEventHandler<SiteCreatedIntegrationEvent>
{
    public override async Task Handle(
        SiteCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await handler.Handle(
            new CreateBreweryCommand(
                integrationEvent.SiteId,
                integrationEvent.Name,
                $"Brewery attached to {integrationEvent.Name}",
                TimeRange.NineToFive()),
            cancellationToken);
    }
}