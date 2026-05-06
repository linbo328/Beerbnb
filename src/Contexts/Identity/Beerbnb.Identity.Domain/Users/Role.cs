namespace Beerbnb.Identity.Domain.Users;

public sealed class Role
{
    public static readonly Role PlatformAdmin = new("PlatformAdmin");
    public static readonly Role BnbOwner = new("BnbOwner");
    public static readonly Role Customer = new("Customer");

    private Role(string name)
    {
        Name = name;
    }

    private Role()
    {
    }

    public string Name { get; private set; } = string.Empty;
}
