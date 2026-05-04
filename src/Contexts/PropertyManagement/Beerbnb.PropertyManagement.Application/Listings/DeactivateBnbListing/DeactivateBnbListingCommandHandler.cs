using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.DeactivateBnbListing;

internal sealed class DeactivateBnbListingCommandHandler(
    IBnbListingRepository bnbListingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<DeactivateBnbListingCommand>
{
    public async Task<Result> Handle(DeactivateBnbListingCommand request, CancellationToken cancellationToken)
    {
        var listing = await bnbListingRepository.GetAsync(new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
        {
            return Result.Failure(Error.NotFound("Listing.NotFound", $"The listing with Id {request.ListingId} was not found"));
        }

        listing.ChangeStatus(ListingStatus.Inactive);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}