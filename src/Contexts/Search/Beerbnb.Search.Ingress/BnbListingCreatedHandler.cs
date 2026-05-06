using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BnbListingCreatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BnbListingCreatedIntegrationEvent>
{
    public override async Task Handle(
        BnbListingCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpsertAsync(new SearchDocument
        {
            Id = integrationEvent.ListingId,
            Type = "Listing",
            Name = integrationEvent.Name,
            Description = integrationEvent.Description,
            Status = "Active",
            SiteId = integrationEvent.SiteId,
            MaxGuests = integrationEvent.MaxGuests,
            BedroomCount = integrationEvent.BedroomCount,
            BathroomCount = integrationEvent.BathroomCount,
            BasePrice = new SearchPrice { Amount = integrationEvent.BasePriceAmount, Currency = integrationEvent.BasePriceCurrency },
            CleaningFee = new SearchPrice { Amount = integrationEvent.CleaningFeeAmount, Currency = integrationEvent.CleaningFeeCurrency },
            CancellationPolicy = HandlersPolicy.MapCancellationPolicy(integrationEvent.CancellationPolicy)
        }, cancellationToken);
    }
}
