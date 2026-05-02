using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Reservation.Application.Reservations.MarkInventoryHeld;

internal sealed class MarkInventoryHeldCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork,
    ILogger<MarkInventoryHeldCommandHandler> logger)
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

        ReservationStatus previousStatus = reservation.Status;
        Guid? previousHoldId = reservation.InventoryHoldId;

        reservation.MarkInventoryHeld(request.HoldId);

        if (previousStatus == reservation.Status && previousHoldId == reservation.InventoryHoldId)
        {
            logger.LogInformation(
                "Ignored inventory hold transition. ReservationId: {ReservationId}, Status: {Status}, HoldId: {HoldId}",
                reservation.Id,
                reservation.Status,
                request.HoldId);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
