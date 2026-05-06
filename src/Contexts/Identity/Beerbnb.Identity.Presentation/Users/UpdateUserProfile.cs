using System.Security.Claims;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Infrastructure.Authentication;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Identity.Application.Users.UpdateUser;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Identity.Presentation.Users;

internal sealed class UpdateUserProfile : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("users/profile", async (UpdateUserProfileRequest request,  ClaimsPrincipal claims, ICommandHandler<UpdateUserCommand> handler,
                CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new UpdateUserCommand(
                claims.GetUserId(),
                request.FirstName,
                request.LastName), cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization()
        .WithTags(Tags.Users);
    }

    internal sealed class UpdateUserProfileRequest
    {
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;    }
}
