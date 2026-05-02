using Beerbnb.Common.Application.Authorization;
using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Identity.Application.Users.GetUserPermissions;

public sealed record GetUserPermissionsQuery(string IdentityId) : IQuery<PermissionsResponse>;
