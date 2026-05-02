using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reservation.Application.Abstractions.Data;
using Beerbnb.Reservation.Domain.Reservations;

namespace Beerbnb.Reservation.Application.Reservations.RequestReservation;

internal sealed class RequestReservationCommandHandler(
    IReservationRepository reservationRepository,
    IUnitOfWork unitOfWork)
    : ICommandHandler<RequestReservationCommand, Guid>
{
    public async Task<Result<Guid>> Handle(RequestReservationCommand request, CancellationToken cancellationToken)
    {
        Result<Domain.Reservations.Reservation> createResult = Domain.Reservations.Reservation.Create(
            request.ListingId,
            request.GuestId,
            request.CheckIn,
            request.CheckOut,
            request.GuestCount,
            request.Amount,
            request.BrewSelectionRequired);

        if (createResult.IsFailure)
        {
            return Result.Failure<Guid>(createResult.Error);
        }

        reservationRepository.Insert(createResult.Value);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return createResult.Value.Id;
    }
}
