using System.Security.Claims;
using Beerbnb.Common.Application.Authorization;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Infrastructure.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.DependencyInjection;

namespace Beerbnb.Common.Infrastructure.Authorization;

internal sealed class CustomClaimsTransformation(IServiceScopeFactory serviceScopeFactory) : IClaimsTransformation
{
    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        ClaimsIdentity? authenticatedIdentity = principal.Identities.FirstOrDefault(i => i.IsAuthenticated);
        if (authenticatedIdentity is null)
        {
            return principal;
        }

        if (principal.HasClaim(c => c.Type == CustomClaims.Permission))
        {
            return principal;
        }

        using IServiceScope scope = serviceScopeFactory.CreateScope();

        IPermissionService permissionService = scope.ServiceProvider.GetRequiredService<IPermissionService>();

        string identityId;
        try
        {
            identityId = principal.GetIdentityId();
        }
        catch (BeerbnbException)
        {
            return principal;
        }

        Result<PermissionsResponse> result = await permissionService.GetUserPermissionsAsync(identityId);

        if (result.IsFailure)
        {
            return principal;
        }

        var claimsIdentity = new ClaimsIdentity();

        if (!principal.HasClaim(c => c.Type == CustomClaims.Sub))
        {
            claimsIdentity.AddClaim(new Claim(CustomClaims.Sub, result.Value.UserId.ToString()));
        }

        foreach (string permission in result.Value.Permissions)
        {
            claimsIdentity.AddClaim(new Claim(CustomClaims.Permission, permission));
        }

        principal.AddIdentity(claimsIdentity);

        return principal;
    }
}
