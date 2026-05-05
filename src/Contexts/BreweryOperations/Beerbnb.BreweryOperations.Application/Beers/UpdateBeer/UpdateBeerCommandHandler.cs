using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Beers.UpdateBeer;

internal sealed class UpdateBeerCommandHandler(
    IBeerRepository beerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateBeerCommand>
{
    public async Task<Result> Handle(UpdateBeerCommand request, CancellationToken cancellationToken)
    {
        Beer? beer = await beerRepository.GetByIdAsync(request.BeerId, cancellationToken);

        if (beer is null)
        {
            return Result.Failure(BeerErrors.NotFound(request.BeerId));
        }

        beer.Update(request.Name, request.Style, request.Abv, request.Ibu, request.Description);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}