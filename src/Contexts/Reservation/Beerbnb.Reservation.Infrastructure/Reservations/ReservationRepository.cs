using Beerbnb.Reservation.Domain.Reservations;
using Beerbnb.Reservation.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Reservation.Infrastructure.Reservations;

internal sealed class ReservationRepository(ReservationDbContext context) : IReservationRepository
{
    public void Insert(Domain.Reservations.Reservation reservation)
    {
        context.Reservations.Add(reservation);
    }

    public async Task<Domain.Reservations.Reservation?> GetByIdAsync(
        Guid reservationId,
        CancellationToken cancellationToken = default)
    {
        return await context.Reservations
            .SingleOrDefaultAsync(r => r.Id == reservationId, cancellationToken);
    }
}
