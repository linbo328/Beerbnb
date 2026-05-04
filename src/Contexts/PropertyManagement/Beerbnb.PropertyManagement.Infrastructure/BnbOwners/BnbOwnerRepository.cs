using Beerbnb.PropertyManagement.Domain.BnbOwners;
using Beerbnb.PropertyManagement.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.PropertyManagement.Infrastructure.BnbOwners;

internal sealed class BnbOwnerRepository(PropertyManagementDbContext context) : IBnbOwnerRepository
{
    public async Task<BnbOwner?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await context.BnbOwners.SingleOrDefaultAsync(o => o.UserId == userId, cancellationToken);
    }

    public void Insert(BnbOwner bnbOwner)
    {
        context.BnbOwners.Add(bnbOwner);
    }
}
