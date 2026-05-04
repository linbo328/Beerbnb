using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.PropertyManagement.Application.Abstractions.Data;
using Beerbnb.PropertyManagement.Domain.Listings;

namespace Beerbnb.PropertyManagement.Application.Listings.ChangeBnbListingPrice;

internal sealed class ChangeBnbListingPriceCommandHandler(
    IBnbListingRepository bnbListingRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ChangeBnbListingPriceCommand>
{
    public async Task<Result> Handle(ChangeBnbListingPriceCommand request, CancellationToken cancellationToken)
    {
        var listing = await bnbListingRepository.GetAsync(new ListingId(request.ListingId), cancellationToken);

        if (listing is null)
        {
            return Result.Failure(Error.NotFound("Listing.NotFound", $"The listing with Id {request.ListingId} was not found"));
        }

        var basePricePerNight = Money.Create(request.BasePricePerNight, Currency.FromCode(request.Currency));
        var cleaningFee = Money.Create(request.CleaningFee, Currency.FromCode(request.Currency));

        listing.SetPrice(basePricePerNight, cleaningFee);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}