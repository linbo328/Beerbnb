using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.ActivateBnbListing;

internal sealed class ActivateBnbListingCommandHandler(
    IBnbListingRepository bnbListingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ActivateBnbListingCommand>
{
    public async Task<Result> Handle(ActivateBnbListingCommand request, CancellationToken cancellationToken)
    {
        var listing = await bnbListingRepository.GetAsync(new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
        {
            return Result.Failure(Error.NotFound("Listing.NotFound", $"The listing with Id {request.ListingId} was not found"));
        }

        listing.ChangeStatus(ListingStatus.Active);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}