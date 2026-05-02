using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.MarkBrewCapacityHeld;

internal sealed class MarkBrewCapacityHeldCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<MarkBrewCapacityHeldCommandHandler> logger)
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

        ReservationStatus previousStatus = reservation.Status;
        Guid? previousHoldId = reservation.BrewHoldId;

        reservation.MarkBrewHeld(request.BrewHoldId);

        if (previousStatus == reservation.Status && previousHoldId == reservation.BrewHoldId)
        {
            logger.LogInformation(
                "Ignored brew hold transition. ReservationId: {ReservationId}, Status: {Status}, BrewHoldId: {BrewHoldId}",
                reservation.Id,
                reservation.Status,
                request.BrewHoldId);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
