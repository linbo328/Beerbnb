using Beerbnb.Brewery.Domain.BrewCapacityHolds;
using Beerbnb.Brewery.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Brewery.Infrastructure.BrewCapacityHolds;

internal sealed class BrewCapacityHoldRepository(BreweryDbContext context) : IBrewCapacityHoldRepository
{
    public async Task<BrewCapacityHold?> FindByReservationIdAsync(Guid reservationId, CancellationToken cancellationToken = default)
    {
        return await context.BrewCapacityHolds.SingleOrDefaultAsync(c => c.ReservationId == reservationId, cancellationToken);
    }

    public async Task<BrewCapacityHold?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.BrewCapacityHolds.SingleOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public void Insert(BrewCapacityHold brewCapacityHold)
    {
        context.BrewCapacityHolds.Add(brewCapacityHold);
    }
}