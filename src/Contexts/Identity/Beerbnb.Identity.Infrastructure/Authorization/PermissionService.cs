using Beerbnb.Common.Application.Authorization;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Identity.Application.Users.GetUserPermissions;

namespace Beerbnb.Identity.Infrastructure.Authorization;

internal sealed class PermissionService(IQueryHandler<GetUserPermissionsQuery, PermissionsResponse> handler) : IPermissionService
{
    public async Task<Result<PermissionsResponse>> GetUserPermissionsAsync(string identityId)
    {
        return await handler.Handle(new GetUserPermissionsQuery(identityId), CancellationToken.None);
    }
}
