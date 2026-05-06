using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BnbListingDeactivatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BnbListingDeactivatedIntegrationEvent>
{
    public override async Task Handle(
        BnbListingDeactivatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.ListingId, doc =>
        {
            doc.Status = "Inactive";
        }, cancellationToken);
    }
}
