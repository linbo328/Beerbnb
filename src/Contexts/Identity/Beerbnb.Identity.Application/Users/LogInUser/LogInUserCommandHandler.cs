using Beerbnb.Common.Application.DateTimeProvider;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Identity.Application.Abstractions.Identity;

namespace Beerbnb.Identity.Application.Users.LogInUser;

internal sealed class LogInUserCommandHandler(
    IIdentityProviderService identityProviderService,
    IDateTimeProvider dateTimeProvider)
    : ICommandHandler<LogInUserCommand, LogInUserResponse>
{
    public async Task<Result<LogInUserResponse>> Handle(LogInUserCommand request, CancellationToken cancellationToken)
    {
        Result<TokenResponse> result = await identityProviderService.LogInUserAsync(
            request.Email,
            request.Password,
            cancellationToken);

        if (result.IsFailure)
        {
            return Result.Failure<LogInUserResponse>(result.Error);
        }

        DateTime now = dateTimeProvider.UtcNow;

        return new LogInUserResponse(
            result.Value.AccessToken,
            result.Value.RefreshToken,
            now.AddSeconds(result.Value.AccessTokenExpiresIn),
            now.AddSeconds(result.Value.RefreshTokenExpiresIn));
    }
}
