using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.ExpireReservation;

internal sealed class ExpireReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<ExpireReservationCommandHandler> logger)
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

        ReservationStatus previousStatus = reservation.Status;

        reservation.Expire(request.Reason);

        if (previousStatus == reservation.Status)
        {
            logger.LogInformation(
                "Ignored expire transition. ReservationId: {ReservationId}, Status: {Status}, Reason: {Reason}",
                reservation.Id,
                reservation.Status,
                request.Reason);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
