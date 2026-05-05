namespace Beerbnb.PropertyManagement.Domain.Listings;

public interface IBnbListingRepository
{
    Task<BnbListing?> GetAsync(Guid id, CancellationToken cancellationToken = default);
    void Insert(BnbListing listing);
}