using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdatePourPrice;

internal sealed class UpdatePourPriceCommandHandler(
    IBreweryRepository breweryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdatePourPriceCommand>
{
    public async Task<Result> Handle(UpdatePourPriceCommand request, CancellationToken cancellationToken)
    {
        Brewery? brewery = await breweryRepository.GetByIdAsync(request.BreweryId, cancellationToken);

        if (brewery is null)
        {
            return Result.Failure(BreweryErrors.NotFound(request.BreweryId));
        }

        brewery.UpdatePourPrice(request.BeerId, request.NewPourPrice);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}