using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Listings.ActivateBnbListing;

internal sealed class BnbListingActivatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BnbListingActivatedDomainEvent>
{
    public override async Task Handle(
        BnbListingActivatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BnbListingActivatedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                domainEvent.ListingId,
                domainEvent.SiteId),
            cancellationToken);
    }
}