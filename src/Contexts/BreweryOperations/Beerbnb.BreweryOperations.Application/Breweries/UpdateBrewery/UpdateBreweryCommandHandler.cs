using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Breweries.UpdateBrewery;

internal sealed class UpdateBreweryCommandHandler(
    IBreweryRepository breweryRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<UpdateBreweryCommand>
{
    public async Task<Result> Handle(UpdateBreweryCommand request, CancellationToken cancellationToken)
    {
        Brewery? brewery = await breweryRepository.GetByIdAsync(request.BreweryId, cancellationToken);

        if (brewery is null)
        {
            return Result.Failure(BreweryErrors.NotFound(request.BreweryId));
        }

        brewery.Update(request.Name, request.Description, request.TastingRoomHours);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}