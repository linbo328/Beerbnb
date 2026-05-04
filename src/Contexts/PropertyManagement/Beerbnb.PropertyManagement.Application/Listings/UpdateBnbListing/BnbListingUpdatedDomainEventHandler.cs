using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;

internal sealed class BnbListingUpdatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BnbListingUpdatedDomainEvent>
{
    public override async Task Handle(
        BnbListingUpdatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        //publish integration event.
        await Task.CompletedTask;
    }
}