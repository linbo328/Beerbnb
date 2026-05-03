using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.ReleaseBrewCapacityHold;

internal sealed class ReleaseBrewCapacityHoldCommandHandler(
    IBrewCapacityHoldRepository brewCapacityHoldRepository, 
    IUnitOfWork unitOfWork) : ICommandHandler<ReleaseBrewCapacityHoldCommand>
{
    public async Task<Result> Handle(ReleaseBrewCapacityHoldCommand request, CancellationToken cancellationToken)
    {
        BrewCapacityHold? brewCapacityHold = await brewCapacityHoldRepository.FindByReservationIdAsync(request.ReservationId, cancellationToken);

        if (brewCapacityHold is null)
        {
            return Result.Failure(BrewCapacityHoldErrors.NotFound(request.ReservationId));
        }

        if (brewCapacityHold.Status is BrewCapacityHoldStatus.Released or BrewCapacityHoldStatus.Rejected)
        {
            return Result.Failure(BrewCapacityHoldErrors.InvalidStatus(request.ReservationId, brewCapacityHold.Status));
        }
        
        brewCapacityHold.Release();
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();       
    }
}