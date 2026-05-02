using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Identity.Integration;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace Beerbnb.Identity.Presentation.TestEvents;

internal sealed class PublishTestEvents : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("test/events/user-registered", async (
                UserRegisteredRequest request,
                IHostEnvironment environment,
                IEventBus eventBus) =>
            {
                if (!environment.IsDevelopment())
                {
                    return Results.NotFound();
                }

                await eventBus.PublishAsync(new UserRegisteredIntegrationEvent(
                    request.EventId ?? Guid.NewGuid(),
                    DateTime.UtcNow,
                    request.UserId,
                    request.Email,
                    request.FirstName,
                    request.LastName,
                    request.IsBnbOwner));

                return Results.Accepted();
            })
            .AllowAnonymous()
            .WithTags(Tags.Users);
    }

    internal sealed class UserRegisteredRequest
    {
        public Guid? EventId { get; init; }
        public Guid UserId { get; init; }
        public string Email { get; init; } = string.Empty;
        public string FirstName { get; init; } = string.Empty;
        public string LastName { get; init; } = string.Empty;
        public bool IsBnbOwner { get; init; }
    }
}
