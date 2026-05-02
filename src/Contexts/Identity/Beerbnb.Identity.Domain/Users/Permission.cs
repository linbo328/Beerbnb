namespace Beerbnb.Identity.Domain.Users;

public sealed class Permission
{
    public static readonly Permission UserRead = new("users:read");
    public static readonly Permission UserUpdate = new("users:update");

    public Permission(string code)
    {
        Code = code;
    }

    public string Code { get; }
}
