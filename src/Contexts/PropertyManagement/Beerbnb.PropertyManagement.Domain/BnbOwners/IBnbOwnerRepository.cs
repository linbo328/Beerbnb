namespace Beerbnb.PropertyManagement.Domain.BnbOwners;

public interface IBnbOwnerRepository
{
    Task<BnbOwner?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(BnbOwner bnbOwner);
}
