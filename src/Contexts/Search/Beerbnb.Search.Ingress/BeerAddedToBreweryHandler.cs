using Beerbnb.BreweryOperations.Integration;
using Beerbnb.Common.Application.EventBus;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BeerAddedToBreweryHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BeerAddedToBreweryIntegrationEvent>
{
    public override async Task Handle(
        BeerAddedToBreweryIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.BreweryId, doc =>
        {
            doc.Beers.RemoveAll(b => b.Id == integrationEvent.BeerId);
            doc.Beers.Add(new SearchBeer
            {
                Id = integrationEvent.BeerId,
                Name = integrationEvent.BeerName,
                Style = integrationEvent.BeerStyle,
                Status = "Available"
            });
        }, cancellationToken);
    }
}
