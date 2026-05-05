using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Identity.Application.Users.LogInUser;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Identity.Presentation.Users;

internal sealed class LogInUser : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/login", async (
                LogInUserRequest request, 
                ICommandHandler<LogInUserCommand, LogInUserResponse> handler, 
                CancellationToken cancellationToken) =>
        {
            Result<LogInUserResponse> result = await handler.Handle(new LogInUserCommand(
                request.Email,
                request.Password), cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .AllowAnonymous()
        .WithTags(Tags.Users);
    }

    internal sealed class LogInUserRequest
    {
        public required string Email { get; init; }

        public required string Password { get; init; }
    }
}
