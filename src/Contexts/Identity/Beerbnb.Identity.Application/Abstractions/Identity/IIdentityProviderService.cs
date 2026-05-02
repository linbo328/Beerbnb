using Beerbnb.Common.Domain;

namespace Beerbnb.Identity.Application.Abstractions.Identity;

public interface IIdentityProviderService
{
    Task<Result<string>> RegisterUserAsync(UserModel user, CancellationToken cancellationToken = default);

    Task<Result<TokenResponse>> LogInUserAsync(
        string email,
        string password,
        CancellationToken cancellationToken = default);
}
