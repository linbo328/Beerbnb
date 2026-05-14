using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Identity.Application.Users.UpdateUser;

public sealed record UpdateUserCommand(Guid UserId, string FirstName, string LastName) : ICommand;
