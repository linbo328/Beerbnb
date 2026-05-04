namespace Beerbnb.PropertyManagement.Domain.Sites;

public interface ISiteRepository
{
    Task<Site?> GetAsync(SiteId id, CancellationToken cancellationToken = default);
    void Insert(Site site);
}