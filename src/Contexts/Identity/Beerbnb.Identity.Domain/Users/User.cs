using Beerbnb.Common.Domain;

namespace Beerbnb.Identity.Domain.Users;

public sealed class User : AggregateRoot<Guid>
{
    private readonly List<Role> _roles = [];

    private User()
    {
    }

    public string Email { get; private set; } = string.Empty;

    public string FirstName { get; private set; } = string.Empty;

    public string LastName { get; private set; } = string.Empty;

    public string IdentityId { get; private set; } = string.Empty;

    public bool IsBnbOwner { get; private set; }

    public IReadOnlyCollection<Role> Roles => _roles.ToList();

    public static User Create(string email, string firstName, string lastName, string identityId, bool isBnbOwner)
    {
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            FirstName = firstName,
            LastName = lastName,
            IdentityId = identityId,
            IsBnbOwner = isBnbOwner
        };

        user._roles.Add(Role.Customer);
        
        if (isBnbOwner)
        {
            user._roles.Add(Role.BnbOwner);
        }

        user.Raise(new UserRegisteredDomainEvent(user.Id, user.IsBnbOwner));

        return user;
    }

    public void Update(string firstName, string lastName)
    {
        if (FirstName == firstName && LastName == lastName)
        {
            return;
        }

        FirstName = firstName;
        LastName = lastName;

        Raise(new UserProfileUpdatedDomainEvent(Id, FirstName, LastName));
    }
}
