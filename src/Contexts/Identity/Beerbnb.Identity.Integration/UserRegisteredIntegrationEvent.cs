using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Identity.Integration;

public sealed class UserRegisteredIntegrationEvent : IntegrationEvent
{
    public UserRegisteredIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid userId,
        string email,
        string firstName,
        string lastName,
        bool isBnbOwner)
        : base(id, occurredOnUtc)
    {
        UserId = userId;
        Email = email;
        FirstName = firstName;
        LastName = lastName;
        IsBnbOwner = isBnbOwner;
    }

    public Guid UserId { get; init; }

    public string Email { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public bool IsBnbOwner { get; init; }
}
