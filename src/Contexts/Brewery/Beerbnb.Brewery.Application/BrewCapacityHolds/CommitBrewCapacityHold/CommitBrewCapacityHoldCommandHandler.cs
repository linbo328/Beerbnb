using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.CommitBrewCapacityHold;

internal sealed class CommitBrewCapacityHoldCommandHandler(
    IBrewCapacityHoldRepository brewCapacityHoldRepository, 
    IUnitOfWork unitOfWork) : ICommandHandler<CommitBrewCapacityHoldCommand>
{
    public async Task<Result> Handle(CommitBrewCapacityHoldCommand request, CancellationToken cancellationToken)
    {
        BrewCapacityHold? brewCapacityHold = await brewCapacityHoldRepository.FindByReservationIdAsync(request.ReservationId, cancellationToken);

        if (brewCapacityHold is null)
        {
            return Result.Failure(BrewCapacityHoldErrors.NotFound(request.ReservationId));
        }
        
        brewCapacityHold.Commit();
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();       
    }
}