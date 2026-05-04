using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.BnbOwners;

public sealed class BnbOwner : AggregateRoot<Guid>
{
    private BnbOwner()
    {
    }

    public Guid UserId { get; private set; }
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    public static BnbOwner Create(Guid userId, string email, string firstName, string lastName)
    {
        var bnbOwner = new BnbOwner
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };

        return bnbOwner;
    }

    public void Update(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }
}
