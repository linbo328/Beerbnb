using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.CancelReservation;

internal sealed class CancelReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<CancelReservationCommand>
{
    public async Task<Result> Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.Cancel(request.Reason);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
