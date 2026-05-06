using Beerbnb.Common.Application.EventBus;
using Beerbnb.PropertyManagement.Integration;
using Beerbnb.Search.Application.Documents;
using Beerbnb.Search.Application.Search;

namespace Beerbnb.Search.Ingress;

internal sealed class SiteCreatedHandler(ISearchDocumentWriter writer)
    : IntegrationEventHandler<SiteCreatedIntegrationEvent>
{
    public override async Task Handle(
        SiteCreatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken)
    {
        var location = new SearchLocation
        {
            City = integrationEvent.City,
            Suburb = integrationEvent.Suburb,
            State = integrationEvent.State,
            Country = integrationEvent.Country
        };

        await writer.UpsertAsync(new SearchDocument
        {
            Id = integrationEvent.SiteId,
            Type = "Site",
            Name = integrationEvent.Name,
            Location = location,
            Status = "Active"
        }, cancellationToken);
    }
}
