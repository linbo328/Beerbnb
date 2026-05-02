using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Identity.Application.Users.LogInUser;

public sealed record LogInUserCommand(string Email, string Password) : ICommand<LogInUserResponse>;
