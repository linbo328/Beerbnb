using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Domain.Sites;

namespace Beerbnb.PropertyManagement.Application.Listings.CreateBnbListing;

internal sealed class CreateBnbListingCommandHandler(
    IBnbListingRepository bnbListingRepository,
    ISiteRepository siteRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CreateBnbListingCommand, ListingId>
{
    public async Task<Result<ListingId>> Handle(CreateBnbListingCommand request, CancellationToken cancellationToken)
    {
        var site = await siteRepository.GetAsync(new SiteId(request.SiteId), cancellationToken);

        if (site is null)
        {
            return Result.Failure<ListingId>(Error.NotFound("Site.NotFound", $"The site with Id {request.SiteId} was not found"));
        }

        var basePricePerNight = Money.Create(request.BasePriceAmount, Currency.FromCode(request.BasePriceCurrency));
        var cleaningFee = Money.Create(request.CleaningFeeAmount, Currency.FromCode(request.CleaningFeeCurrency));
        var checkInTime = new Time(request.CheckInHour, request.CheckInMinute);
        var checkOutTime = new Time(request.CheckOutHour, request.CheckOutMinute);
        var cancellationPolicy = (CancellationPolicy)request.CancellationPolicy;

        var listing = BnbListing.Create(
            site.Id,
            request.Name,
            request.Description,
            request.MaxGuests,
            request.BedroomCount,
            request.BathroomCount,
            basePricePerNight,
            cleaningFee,
            checkInTime,
            checkOutTime,
            cancellationPolicy);

        bnbListingRepository.Insert(listing);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return listing.Id;
    }
}
