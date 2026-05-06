using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.PropertyManagement.Application.Listings.ActivateBnbListing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Ingress.Listings;

internal sealed class ActivateBnbListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}/activate", async (
            Guid listingId,
            ICommandHandler<ActivateBnbListingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new ActivateBnbListingCommand(listingId), cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.PropertyManagementActivateBnbListing.Code)
        .WithTags(Tags.Listings);
    }
}
