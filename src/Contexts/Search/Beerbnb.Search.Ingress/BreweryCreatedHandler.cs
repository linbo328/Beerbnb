using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BreweryCreatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BreweryCreatedIntegrationEvent>
{
    public override async Task Handle(
        BreweryCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpsertAsync(new SearchDocument
        {
            Id = integrationEvent.BreweryId,
            Type = "Brewery",
            Name = integrationEvent.Name,
            Description = integrationEvent.Description,
            Status = "Active"
        }, cancellationToken);
    }
}
