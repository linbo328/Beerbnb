namespace Beerbnb.BreweryOperations.Domain.Beers;

public interface IBeerRepository
{
    Task<Beer?> GetByIdAsync(BeerId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Beer>> GetByIdsAsync(IEnumerable<BeerId> ids, CancellationToken cancellationToken = default);
    void Insert(Beer beer);
}