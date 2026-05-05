using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;

internal sealed class AddBeerToBreweryCommandHandler(
    IBreweryRepository breweryRepository,
    IBeerRepository beerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<AddBeerToBreweryCommand>
{
    public async Task<Result> Handle(AddBeerToBreweryCommand request, CancellationToken cancellationToken)
    {
        Brewery? brewery = await breweryRepository.GetByIdAsync(request.BreweryId, cancellationToken);

        if (brewery is null)
        {
            return Result.Failure(BreweryErrors.NotFound(request.BreweryId));
        }

        Beer? beer = await beerRepository.GetByIdAsync(request.BeerId, cancellationToken);

        if (beer is null)
        {
            return Result.Failure(BeerErrors.NotFound(request.BeerId));
        }

        brewery.AddBeer(beer, request.PourSize, request.PourPrice);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}