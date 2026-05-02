using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Identity.Application.Users.GetUser;

public sealed record GetUserQuery(Guid UserId) : IQuery<UserResponse>;
