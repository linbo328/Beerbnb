using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.BreweryOperations.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.BreweryOperations.Infrastructure.Breweries;

internal sealed class BreweryRepository(BreweryOperationsDbContext context) : IBreweryRepository
{
    public async Task<Brewery?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Breweries.SingleOrDefaultAsync(b => b.Id == id, cancellationToken);
    }

    public void Insert(Brewery brewery)
    {
        context.Breweries.Add(brewery);
    }
}