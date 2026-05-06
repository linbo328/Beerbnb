using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.PropertyManagement.Application.Sites.CreateSite;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Ingress.Sites;

internal sealed class CreateSite : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("sites", async (
            Request request,
            ICommandHandler<CreateSiteCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new CreateSiteCommand(
                request.BnbOwnerId,
                request.Name,
                request.Description,
                request.Street,
                request.Suburb,
                request.City,
                request.State,
                request.PostCode,
                request.Country,
                request.Phone,
                request.Email),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.PropertyManagementCreateSite.Code)
        .WithTags(Tags.Sites);
    }

    internal sealed class Request
    {
        public Guid BnbOwnerId { get; init; }
        public string Name { get; init; } = string.Empty;        public string Description { get; init; } = string.Empty;        public string Street { get; init; } = string.Empty;        public string? Suburb { get; init; }
        public string City { get; init; } = string.Empty;        public string? State { get; init; }
        public string PostCode { get; init; } = string.Empty;        public string Country { get; init; } = string.Empty;        public string Phone { get; init; } = string.Empty;        public string Email { get; init; } = string.Empty;    }
}
