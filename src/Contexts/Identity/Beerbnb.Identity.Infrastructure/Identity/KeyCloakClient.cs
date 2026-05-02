using System.Net.Http.Json;
using Beerbnb.Identity.Application.Abstractions.Identity;
using Microsoft.Extensions.Options;

namespace Beerbnb.Identity.Infrastructure.Identity;

internal sealed class KeyCloakClient(HttpClient httpClient, IOptions<KeyCloakOptions> options)
{
    private readonly KeyCloakOptions _options = options.Value;
    
    internal async Task<string> RegisterUserAsync(UserRepresentation user, CancellationToken cancellationToken = default)
    {
        HttpResponseMessage httpResponseMessage = await httpClient.PostAsJsonAsync(
            "users",
            user,
            cancellationToken);

        httpResponseMessage.EnsureSuccessStatusCode();

        return ExtractIdentityIdFromLocationHeader(httpResponseMessage);
    }
    
    internal async Task<TokenResponse> LogInUserAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default)
    {
        var authRequestParameters = new KeyValuePair<string, string>[]
        {
            new("client_id", _options.PublicClientId),
            new("scope", "openid"),
            new("grant_type", "password"),
            new("username", email),
            new("password", password)
        };

        using var authRequestContent = new FormUrlEncodedContent(authRequestParameters);
        using HttpResponseMessage response = await httpClient.PostAsync(
            _options.TokenUrl,
            authRequestContent,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        AccessTokenResponse? tokenResponse =
            await response.Content.ReadFromJsonAsync<AccessTokenResponse>(cancellationToken);

        if (tokenResponse is null)
        {
            throw new InvalidOperationException("Keycloak token response is null");
        }

        return tokenResponse.ToTokenResponse();
    }

    private static string ExtractIdentityIdFromLocationHeader(
        HttpResponseMessage httpResponseMessage)
    {
        const string usersSegmentName = "users/";

        string? locationHeader = httpResponseMessage.Headers.Location?.PathAndQuery;

        if (locationHeader is null)
        {
            throw new InvalidOperationException("Location header is null");
        }

        int userSegmentValueIndex = locationHeader.IndexOf(
            usersSegmentName,
            StringComparison.InvariantCultureIgnoreCase);

        string identityId = locationHeader.Substring(userSegmentValueIndex + usersSegmentName.Length);

        return identityId;
    }
}
