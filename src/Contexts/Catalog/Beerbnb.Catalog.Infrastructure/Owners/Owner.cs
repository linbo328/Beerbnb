namespace Beerbnb.Catalog.Infrastructure.Owners;

internal sealed class Owner
{
    public Guid Id { get; set; }
    public Guid IdentityUserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
}
