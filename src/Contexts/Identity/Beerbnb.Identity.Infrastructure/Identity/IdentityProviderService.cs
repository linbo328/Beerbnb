using System.Net;
using Beerbnb.Common.Domain;
using Beerbnb.Identity.Application.Abstractions.Identity;
using Microsoft.Extensions.Logging;

namespace Beerbnb.Identity.Infrastructure.Identity;

internal sealed class IdentityProviderService(
    KeyCloakClient keyCloakClient,
    ILogger<IdentityProviderService> logger)
    : IIdentityProviderService
{
    private const string PasswordCredentialType = "password";

    // POST /admin/realms/{realm}/users
    public async Task<Result<string>> RegisterUserAsync(UserModel user, CancellationToken cancellationToken = default)
    {
        var userRepresentation = new UserRepresentation(
            user.Email,
            user.Email,
            user.FirstName,
            user.LastName,
            true,
            true,
            [new CredentialRepresentation(PasswordCredentialType, user.Password, false)]);

        try
        {
            string identityId = await keyCloakClient.RegisterUserAsync(userRepresentation, cancellationToken);

            return identityId;
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.Conflict)
        {
            logger.LogError(exception, "User registration failed");

            return Result.Failure<string>(IdentityProviderErrors.EmailIsNotUnique);
        }
    }

    public async Task<Result<TokenResponse>> LogInUserAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        try
        {
            TokenResponse tokenResponse = await keyCloakClient.LogInUserAsync(
                email,
                password,
                cancellationToken);

            return tokenResponse;
        }
        catch (HttpRequestException exception) when (exception.StatusCode == HttpStatusCode.BadRequest)
        {
            logger.LogInformation(exception, "User login failed due to invalid credentials");

            return Result.Failure<TokenResponse>(IdentityProviderErrors.InvalidCredentials);
        }
    }
}
