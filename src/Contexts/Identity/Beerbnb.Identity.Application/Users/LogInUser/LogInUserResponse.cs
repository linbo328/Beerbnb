namespace Beerbnb.Identity.Application.Users.LogInUser;

public sealed record LogInUserResponse(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpiresAtUtc,
    DateTime RefreshTokenExpiresAtUtc);
