using Beerbnb.BreweryOperations.Application.Abstractions.Data;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.BreweryOperations.Application.Beers.ChangeBeerAvailability;

internal sealed class ChangeBeerAvailabilityCommandHandler(
    IBeerRepository beerRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ChangeBeerAvailabilityCommand>
{
    public async Task<Result> Handle(ChangeBeerAvailabilityCommand request, CancellationToken cancellationToken)
    {
        Beer? beer = await beerRepository.GetByIdAsync(request.BeerId, cancellationToken);

        if (beer is null)
        {
            return Result.Failure(BeerErrors.NotFound(request.BeerId));
        }

        beer.ChangeAvailability(request.NewStatus);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}