using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;

internal sealed class UpdateBnbListingCommandHandler(
    IBnbListingRepository bnbListingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateBnbListingCommand>
{
    public async Task<Result> Handle(UpdateBnbListingCommand request, CancellationToken cancellationToken)
    {
        var listing = await bnbListingRepository.GetAsync(new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
        {
            return Result.Failure(Error.NotFound("Listing.NotFound", $"The listing with Id {request.ListingId} was not found"));
        }

        var checkInTime = Time.FromTimeString(request.CheckInTime);
        var checkOutTime = Time.FromTimeString(request.CheckOutTime);
        var cancellationPolicy = (CancellationPolicy)(request.CancellationPolicy);

        listing.Update(
            request.Name,
            request.Description,
            request.MaxGuests,
            request.BedroomCount,
            request.BathroomCount,
            checkInTime,
            checkOutTime,
            cancellationPolicy);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
