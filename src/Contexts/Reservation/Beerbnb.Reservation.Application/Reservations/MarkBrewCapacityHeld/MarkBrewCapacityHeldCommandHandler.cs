using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.MarkBrewCapacityHeld;

internal sealed class MarkBrewCapacityHeldCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<MarkBrewCapacityHeldCommand>
{
    public async Task<Result> Handle(MarkBrewCapacityHeldCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.MarkBrewHeld(request.BrewHoldId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
