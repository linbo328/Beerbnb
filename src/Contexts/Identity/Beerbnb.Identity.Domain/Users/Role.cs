namespace Beerbnb.Identity.Domain.Users;

public sealed class Role
{
    public static readonly Role PlatformAdmin = new("PlatformAdmin");
    public static readonly Role DealershipAdmin = new("DealershipAdmin");
    public static readonly Role BranchAdmin = new("BranchAdmin");
    public static readonly Role Member = new("Member");

    private Role(string name)
    {
        Name = name;
    }

    private Role()
    {
    }

    public string Name { get; private set; }
}
