using Beerbnb.Common.Domain;

namespace Beerbnb.Identity.Application.Abstractions.Identity;

public static class IdentityProviderErrors
{
    public static readonly Error EmailIsNotUnique = Error.Conflict(
        "Identity.EmailIsNotUnique",
        "The specified email is not unique.");

    public static readonly Error InvalidCredentials = Error.Problem(
        "Identity.InvalidCredentials",
        "The provided email or password is invalid.");
}
