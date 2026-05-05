namespace Beerbnb.PropertyManagement.Domain.Sites;

public interface ISiteRepository
{
    Task<Site?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(Site site);
}