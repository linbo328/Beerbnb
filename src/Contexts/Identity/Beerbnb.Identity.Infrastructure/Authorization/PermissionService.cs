using Beerbnb.Common.Application.Authorization;
using Beerbnb.Common.Domain;
using Beerbnb.Identity.Application.Users.GetUserPermissions;
using MediatR;

namespace Beerbnb.Identity.Infrastructure.Authorization;

internal sealed class PermissionService(ISender sender) : IPermissionService
{
    public async Task<Result<PermissionsResponse>> GetUserPermissionsAsync(string identityId)
    {
        return await sender.Send(new GetUserPermissionsQuery(identityId));
    }
}
