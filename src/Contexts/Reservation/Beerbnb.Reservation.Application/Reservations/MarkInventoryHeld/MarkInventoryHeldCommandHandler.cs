using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.MarkInventoryHeld;

internal sealed class MarkInventoryHeldCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<MarkInventoryHeldCommand>
{
    public async Task<Result> Handle(MarkInventoryHeldCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.MarkInventoryHeld(request.HoldId);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
