namespace Beerbnb.Catalog.Infrastructure.Listings;

internal sealed class Listing
{
    public Guid Id { get; set; }
    public Guid HostId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
    public string BreweryName { get; set; } = string.Empty;
    public int MaxGuests { get; set; }
    public decimal NightlyRate { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
}
