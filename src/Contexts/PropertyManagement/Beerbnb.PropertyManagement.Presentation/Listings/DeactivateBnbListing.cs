using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.PropertyManagement.Application.Listings.DeactivateBnbListing;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Presentation.Listings;

internal sealed class DeactivateBnbListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}/deactivate", async (Guid listingId, ISender sender) =>
        {
            Result result = await sender.Send(new DeactivateBnbListingCommand(listingId));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.DeactivateListing)
        .WithTags(Tags.Listings);
    }
}
