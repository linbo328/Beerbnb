namespace Beerbnb.PropertyManagement.Domain.BnbOwners;

public interface IBnbOwnerRepository
{
    Task<BnbOwner?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    void Insert(BnbOwner bnbOwner);
}
