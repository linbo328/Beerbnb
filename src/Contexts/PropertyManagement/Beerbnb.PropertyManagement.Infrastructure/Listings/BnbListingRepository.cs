using Beerbnb.PropertyManagement.Domain.Listings;
using Beerbnb.PropertyManagement.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.PropertyManagement.Infrastructure.Listings;

internal sealed class BnbListingRepository(PropertyManagementDbContext context) : IBnbListingRepository
{
    public async Task<BnbListing?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Listings.SingleOrDefaultAsync(l => l.Id == id, cancellationToken);
    }

    public void Insert(BnbListing listing)
    {
        context.Listings.Add(listing);
    }
}
