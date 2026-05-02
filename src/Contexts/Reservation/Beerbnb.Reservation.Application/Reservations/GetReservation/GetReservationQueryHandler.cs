using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.GetReservation;

internal sealed class GetReservationQueryHandler(IReservationRepository reservationRepository)
    : IQueryHandler<GetReservationQuery, ReservationResponse>
{
    public async Task<Result<ReservationResponse>> Handle(GetReservationQuery request, CancellationToken cancellationToken)
    {
        Domain.Reservations.Reservation? reservation =
            await reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);

        if (reservation is null)
        {
            return Result.Failure<ReservationResponse>(ReservationErrors.NotFound);
        }

        return new ReservationResponse
        {
            Id = reservation.Id,
            ListingId = reservation.ListingId,
            GuestId = reservation.GuestId,
            CheckIn = reservation.CheckIn,
            CheckOut = reservation.CheckOut,
            GuestCount = reservation.GuestCount,
            Amount = reservation.Amount,
            Status = reservation.Status.ToString(),
            InventoryHoldId = reservation.InventoryHoldId,
            BrewHoldId = reservation.BrewHoldId,
            BrewSelectionRequired = reservation.BrewSelectionRequired,
            RefundedAmount = reservation.RefundedAmount,
            RefundedOnUtc = reservation.RefundedOnUtc,
            CreatedOnUtc = reservation.CreatedOnUtc,
            UpdatedOnUtc = reservation.UpdatedOnUtc
        };
    }
}
