using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BnbListingActivatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BnbListingActivatedIntegrationEvent>
{
    public override async Task Handle(
        BnbListingActivatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.ListingId, doc =>
        {
            doc.Status = "Active";
        }, cancellationToken);
    }
}
