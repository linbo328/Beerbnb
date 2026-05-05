namespace Beerbnb.BreweryOperations.Domain.Breweries;

public interface IBreweryRepository
{
    Task<Brewery?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Brewery?> GetBySiteIdAsync(Guid siteId, CancellationToken cancellationToken = default);
    void Insert(Brewery brewery);
}
