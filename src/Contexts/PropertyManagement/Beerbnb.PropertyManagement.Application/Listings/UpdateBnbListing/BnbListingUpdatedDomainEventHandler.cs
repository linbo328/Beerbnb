using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;

internal sealed class BnbListingUpdatedDomainEventHandler : DomainEventHandler<BnbListingUpdatedDomainEvent>
{
    public override async Task Handle(
        BnbListingUpdatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        //publish integration event.
        await Task.CompletedTask;
    }
}
