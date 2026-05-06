using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Identity.Application.Users.RegisterUser;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Identity.Presentation.Users;

internal sealed class RegisterUser : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("users/register", async (
                RegisterUserRequest registerUserRequest, 
                ICommandHandler<RegisterUserCommand, Guid> handler, 
                CancellationToken cancellationToken) =>
            {
                Result<Guid> result = await handler.Handle(new RegisterUserCommand(
                    registerUserRequest.Email,
                    registerUserRequest.Password,
                    registerUserRequest.FirstName,
                    registerUserRequest.LastName,
                    registerUserRequest.IsBnbOwner),
                    cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .AllowAnonymous()
        .WithTags(Tags.Users);
    }

    internal sealed class RegisterUserRequest
    {
        public string Email { get; init; } = string.Empty;
        public string Password { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public bool IsBnbOwner { get; init; }
    }
}
