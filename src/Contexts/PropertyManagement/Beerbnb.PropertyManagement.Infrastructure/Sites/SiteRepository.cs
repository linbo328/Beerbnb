using Beerbnb.PropertyManagement.Domain.Sites;
using Beerbnb.PropertyManagement.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.PropertyManagement.Infrastructure.Sites;

internal sealed class SiteRepository(PropertyManagementDbContext context) : ISiteRepository
{
    public async Task<Site?> GetAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Sites.SingleOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    public void Insert(Site site)
    {
        context.Sites.Add(site);
    }
}
