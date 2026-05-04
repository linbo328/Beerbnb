using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Integration;

namespace Beerbnb.PropertyManagement.Application.Listings.CreateBnbListing;

internal sealed class BnbListingCreatedDomainEventHandler(IBnbListingRepository bnbListingRepository, IEventBus eventBus)
    : DomainEventHandler<BnbListingCreatedDomainEvent>
{
    public override async Task Handle(BnbListingCreatedDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        var listing = await bnbListingRepository.GetAsync(new ListingId(domainEvent.ListingId), cancellationToken);

        if (listing is null)
        {
            return;
        }

        await eventBus.PublishAsync(
            new BnbListingCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ListingId,
                domainEvent.SiteId,
                listing.Name,
                listing.Description,
                listing.MaxGuests,
                listing.BedroomCount,
                listing.BathroomCount,
                listing.BasePricePerNight.Amount,
                listing.BasePricePerNight.Currency.Code,
                listing.CleaningFee.Amount,
                listing.CleaningFee.Currency.Code,
                new TimeSpan(listing.CheckInTime.Hour, listing.CheckInTime.Minute, 0),
                new TimeSpan(listing.CheckOutTime.Hour, listing.CheckOutTime.Minute, 0),
                (int)listing.CancellationPolicy),
            cancellationToken);
    }
}