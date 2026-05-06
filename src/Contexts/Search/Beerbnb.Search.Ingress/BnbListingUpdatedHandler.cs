using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class BnbListingUpdatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<BnbListingUpdatedIntegrationEvent>
{
    public override async Task Handle(
        BnbListingUpdatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        await writer.UpdateFieldAsync(integrationEvent.ListingId, doc =>
        {
            doc.Name = integrationEvent.Name;
            doc.Description = integrationEvent.Description;
            doc.MaxGuests = integrationEvent.MaxGuests;
            doc.BedroomCount = integrationEvent.BedroomCount;
            doc.BathroomCount = integrationEvent.BathroomCount;
            doc.CancellationPolicy = HandlersPolicy.MapCancellationPolicy(integrationEvent.CancellationPolicy);
        }, cancellationToken);
    }
}
