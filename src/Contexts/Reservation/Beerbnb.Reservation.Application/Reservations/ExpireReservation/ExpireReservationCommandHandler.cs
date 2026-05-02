using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.ExpireReservation;

internal sealed class ExpireReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ExpireReservationCommand>
{
    public async Task<Result> Handle(ExpireReservationCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.Expire(request.Reason);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
