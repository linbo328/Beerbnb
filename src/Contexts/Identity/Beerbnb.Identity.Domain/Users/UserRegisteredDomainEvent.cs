using Beerbnb.Common.Domain;

namespace Beerbnb.Identity.Domain.Users;

public sealed class UserRegisteredDomainEvent(Guid userId, bool isBnbOwner) : DomainEvent
{
    public Guid UserId { get; init; } = userId;

    public bool IsBnbOwner { get; init; } = isBnbOwner;
}
