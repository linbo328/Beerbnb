namespace Beerbnb.Identity.Application.Abstractions.Identity;

public sealed record TokenResponse(
    string AccessToken,
    string RefreshToken,
    int AccessTokenExpiresIn,
    int RefreshTokenExpiresIn);
