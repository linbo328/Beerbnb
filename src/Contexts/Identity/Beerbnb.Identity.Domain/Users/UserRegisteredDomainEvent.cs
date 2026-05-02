using Beerbnb.Common.Domain;

namespace Beerbnb.Identity.Domain.Users;

public sealed class UserRegisteredDomainEvent(Guid userId) : DomainEvent
{
    public Guid UserId { get; init; } = userId;
}
