namespace Beerbnb.BreweryOperations.Domain.Beers;

public interface IBeerRepository
{
    Task<Beer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Beer>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    void Insert(Beer beer);
}