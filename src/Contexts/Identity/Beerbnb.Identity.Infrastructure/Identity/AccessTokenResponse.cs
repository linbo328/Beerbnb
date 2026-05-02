using System.Text.Json.Serialization;
using Beerbnb.Identity.Application.Abstractions.Identity;

namespace Beerbnb.Identity.Infrastructure.Identity;

internal sealed class AccessTokenResponse
{
    [JsonPropertyName("access_token")]
    public required string AccessToken { get; init; }

    [JsonPropertyName("expires_in")]
    public int ExpiresIn { get; init; }

    [JsonPropertyName("refresh_expires_in")]
    public int RefreshExpiresIn { get; init; }

    [JsonPropertyName("refresh_token")]
    public required string RefreshToken { get; init; }

    public TokenResponse ToTokenResponse() =>
        new(AccessToken, RefreshToken, ExpiresIn, RefreshExpiresIn);
}
