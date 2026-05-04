using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Listings.DeactivateBnbListing;

internal sealed class BnbListingDeactivatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BnbListingDeactivatedDomainEvent>
{
    public override async Task Handle(
        BnbListingDeactivatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BnbListingDeactivatedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                domainEvent.ListingId,
                domainEvent.SiteId),
            cancellationToken);
    }
}