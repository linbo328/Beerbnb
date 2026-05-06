using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BnbListingPriceChangedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BnbListingPriceChangedIntegrationEvent>
{
    public override async Task Handle(
        BnbListingPriceChangedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.ListingId, doc =>
        {
            doc.BasePrice = new SearchPrice { Amount = integrationEvent.BasePriceAmount, Currency = integrationEvent.BasePriceCurrency };
            doc.CleaningFee = new SearchPrice { Amount = integrationEvent.CleaningFeeAmount, Currency = integrationEvent.CleaningFeeCurrency };
        }, cancellationToken);
    }
}
