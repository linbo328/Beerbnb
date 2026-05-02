using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.MarkRefundIssued;

internal sealed class MarkRefundIssuedCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<MarkRefundIssuedCommand>
{
    public async Task<Result> Handle(MarkRefundIssuedCommand request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure(ReservationErrors.NotFound);
        }

        reservation.MarkRefundIssued(request.Amount);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
