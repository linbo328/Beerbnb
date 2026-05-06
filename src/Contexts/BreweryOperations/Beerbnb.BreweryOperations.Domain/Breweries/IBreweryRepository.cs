namespace Beerbnb.BreweryOperations.Domain.Breweries;

public interface IBreweryRepository
{
    Task<Brewery?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(Brewery brewery);
}
