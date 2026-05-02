using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.CancelReservation;

internal sealed class CancelReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<CancelReservationCommandHandler> logger)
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

        if (request.GuestId.HasValue && reservation.GuestId != request.GuestId.Value)
        {
            return Result.Failure(ReservationErrors.GuestAccessDenied);
        }

        ReservationStatus previousStatus = reservation.Status;

        reservation.Cancel(request.Reason);

        if (previousStatus == reservation.Status)
        {
            logger.LogInformation(
                "Ignored cancel transition. ReservationId: {ReservationId}, Status: {Status}, Reason: {Reason}",
                reservation.Id,
                reservation.Status,
                request.Reason);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
