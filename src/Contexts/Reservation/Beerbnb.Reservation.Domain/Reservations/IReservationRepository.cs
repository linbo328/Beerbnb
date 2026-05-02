namespace Beerbnb.Reservation.Domain.Reservations;

public interface IReservationRepository
{
    void Insert(Reservation reservation);

    Task<Reservation?> GetByIdAsync(Guid reservationId, CancellationToken cancellationToken = default);
}
