using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Application.Sites.GetSite;
using Beerbnb.PropertyManagement.Domain.Sites;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Sites.CreateSite;

internal sealed class SiteCreatedDomainEventHandler(
    IQueryHandler<GetSiteQuery, SiteResponse> handler,
    IEventBus eventBus)
    : DomainEventHandler<SiteCreatedDomainEvent>
{
    public override async Task Handle(
        SiteCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken)
    {
        Result<SiteResponse> result = await handler.Handle(new GetSiteQuery(domainEvent.SiteId), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(GetSiteQuery), result.Error);
        }

        await eventBus.PublishAsync(
            new SiteCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                result.Value.Id,
                result.Value.BnbOwnerId,
                result.Value.Name,
                result.Value.Street,
                result.Value.Suburb,
                result.Value.City,
                result.Value.State,
                result.Value.PostCode,
                result.Value.Country),
            cancellationToken);
    }
}
