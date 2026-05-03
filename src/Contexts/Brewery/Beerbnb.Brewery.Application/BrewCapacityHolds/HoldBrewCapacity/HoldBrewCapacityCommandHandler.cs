using Beerbnb.Brewery.Application.Abstraction.Data;
using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;

namespace Beerbnb.Brewery.Application.BrewCapacityHolds.HoldBrewCapacity;

internal sealed class HoldBrewCapacityCommandHandler(
    IBrewCapacityHoldRepository brewCapacityHoldRepository, 
    IUnitOfWork unitOfWork) : ICommandHandler<HoldBrewCapacityCommand>
{
    public async Task<Result> Handle(HoldBrewCapacityCommand request, CancellationToken cancellationToken)
    {
        bool alreadyHandled = await brewCapacityHoldRepository.GetAsync(request.ReservationId, cancellationToken) is not null;

        if (alreadyHandled)
        {
            return Result.Failure(BrewCapacityHoldErrors.AlreadyHeld(request.ReservationId));
        }
        
        BrewCapacityHold brewCapacityHold;
        
        // Guests spending less than 50 for a reservation is not allowed to hold the brew capacity.
        // They get what they get :) Move this into some kind of policy later.
        if (request.Amount < 50)
        {
            brewCapacityHold = BrewCapacityHold.CreateRejected(
                request.ReservationId,
                request.ListingId,
                request.CheckIn,
                request.CheckOut,
                "minimum_spending_not_met");
        }
        else
        {
            brewCapacityHold = BrewCapacityHold.CreateHeld(
                request.ReservationId,
                request.ListingId,
                request.CheckIn,
                request.CheckOut);
        }
        
        brewCapacityHoldRepository.Insert(brewCapacityHold);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Result.Success();       
    }
}