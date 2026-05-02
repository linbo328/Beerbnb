using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.ConfirmReservation;

internal sealed class ConfirmReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<ConfirmReservationCommandHandler> logger)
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

        ReservationStatus previousStatus = reservation.Status;

        reservation.Confirm(request.PaymentId, request.CapturedAmount);

        if (previousStatus == reservation.Status)
        {
            logger.LogInformation(
                "Ignored confirm transition. ReservationId: {ReservationId}, Status: {Status}, PaymentId: {PaymentId}",
                reservation.Id,
                reservation.Status,
                request.PaymentId);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
