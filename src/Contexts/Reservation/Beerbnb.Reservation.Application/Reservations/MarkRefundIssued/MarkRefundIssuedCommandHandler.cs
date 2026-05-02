using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.MarkRefundIssued;

internal sealed class MarkRefundIssuedCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<MarkRefundIssuedCommandHandler> logger)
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

        decimal previousRefundedAmount = reservation.RefundedAmount;
        DateTime? previousRefundedOnUtc = reservation.RefundedOnUtc;

        reservation.MarkRefundIssued(request.Amount);

        if (previousRefundedAmount == reservation.RefundedAmount &&
            previousRefundedOnUtc == reservation.RefundedOnUtc)
        {
            logger.LogInformation(
                "Ignored refund transition. ReservationId: {ReservationId}, Status: {Status}, Amount: {Amount}",
                reservation.Id,
                reservation.Status,
                request.Amount);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
