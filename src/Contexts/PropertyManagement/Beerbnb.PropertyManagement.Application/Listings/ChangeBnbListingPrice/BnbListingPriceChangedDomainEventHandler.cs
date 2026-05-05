using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Listings.ChangeBnbListingPrice;

internal sealed class BnbListingPriceChangedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<BnbListingPriceChangedDomainEvent>
{
    public override async Task Handle(
        BnbListingPriceChangedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new BnbListingPriceChangedIntegrationEvent(
                Guid.NewGuid(),
                domainEvent.OccurredOnUtc,
                domainEvent.ListingId,
                domainEvent.SiteId,
                domainEvent.BasePricePerNight.Amount,
                domainEvent.BasePricePerNight.Currency.Code,
                domainEvent.CleaningFee.Amount,
                domainEvent.CleaningFee.Currency.Code),
            cancellationToken);
    }
}