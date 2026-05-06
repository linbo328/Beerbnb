using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BeerRemovedFromBreweryHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BeerRemovedFromBreweryIntegrationEvent>
{
    public override async Task Handle(
        BeerRemovedFromBreweryIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.BreweryId, doc =>
        {
            doc.Beers.RemoveAll(b => b.Id == integrationEvent.BeerId);
        }, cancellationToken);
    }
}
