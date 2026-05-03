using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.RejectBrewCapacityHold;

internal sealed class RejectBrewCapacityHoldCommandHandler(
    IBrewCapacityHoldRepository brewCapacityHoldRepository, 
    IUnitOfWork unitOfWork) : ICommandHandler<RejectBrewCapacityHoldCommand>
{
    public async Task<Result> Handle(RejectBrewCapacityHoldCommand request, CancellationToken cancellationToken)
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
        
        brewCapacityHold.Reject(request.RejectReason);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();       
    }
}