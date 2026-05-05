using Beerbnb.Common.Domain;

namespace Beerbnb.PropertyManagement.Domain.BnbOwners;

public sealed class BnbOwner : AggregateRoot<Guid>
{
    private BnbOwner()
    {
    }
    
    public string Email { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    public static BnbOwner Create(Guid userId, string email, string firstName, string lastName)
    {
        var bnbOwner = new BnbOwner
        {
            Id = userId, // BnbOwner in PropertyManagement should have the same Id as the corresponding user from Identity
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
