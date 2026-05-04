using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.BreweryOperations.Infrastructure.Beers;

internal sealed class BeerRepository(BreweryOperationsDbContext context) : IBeerRepository
{
    public async Task<Beer?> GetByIdAsync(BeerId id, CancellationToken cancellationToken = default)
    {
        return await context.Beers.SingleOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Beer>> GetByIdsAsync(IEnumerable<BeerId> ids, CancellationToken cancellationToken = default)
    {
        return await context.Beers
            .Where(b => ids.Contains(b.Id))
            .ToListAsync(cancellationToken);
    }

    public void Insert(Beer beer)
    {
        context.Beers.Add(beer);
    }
}