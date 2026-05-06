using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.PropertyManagement.Application.Sites.UpdateSite;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Ingress.Sites;

internal sealed class UpdateSite : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("sites/{siteId:guid}", async (
            Guid siteId,
            Request request,
            ICommandHandler<UpdateSiteCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new UpdateSiteCommand(
                siteId,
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
        .RequireAuthorization(Permission.PropertyManagementUpdateSite.Code)
        .WithTags(Tags.Sites);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;        public string Description { get; init; } = string.Empty;        public string Street { get; init; } = string.Empty;        public string? Suburb { get; init; }
        public string City { get; init; } = string.Empty;        public string? State { get; init; }
        public string PostCode { get; init; } = string.Empty;        public string Country { get; init; } = string.Empty;        public string Phone { get; init; } = string.Empty;        public string Email { get; init; } = string.Empty;    }
}
