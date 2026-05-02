using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.ConfirmReservation;

internal sealed class ConfirmReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<ConfirmReservationCommand>
{
    public async Task<Result> Handle(ConfirmReservationCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.Confirm(request.PaymentId, request.CapturedAmount);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
