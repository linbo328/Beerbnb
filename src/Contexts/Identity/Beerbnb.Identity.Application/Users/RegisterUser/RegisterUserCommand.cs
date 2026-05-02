using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Identity.Application.Users.RegisterUser;

public sealed record RegisterUserCommand(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    bool IsBnbOwner)
    : ICommand<Guid>;
