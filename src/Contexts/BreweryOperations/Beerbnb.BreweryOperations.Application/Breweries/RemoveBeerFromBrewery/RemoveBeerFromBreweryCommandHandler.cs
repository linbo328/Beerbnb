using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;

internal sealed class RemoveBeerFromBreweryCommandHandler(
    IBreweryRepository breweryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RemoveBeerFromBreweryCommand>
{
    public async Task<Result> Handle(RemoveBeerFromBreweryCommand request, CancellationToken cancellationToken)
    {
        Brewery? brewery = await breweryRepository.GetByIdAsync(request.BreweryId, cancellationToken);

        if (brewery is null)
        {
            return Result.Failure(BreweryErrors.NotFound(request.BreweryId));
        }

        brewery.RemoveBeer(request.BeerId);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}