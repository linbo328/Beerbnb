using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Presentation.Listings;

internal sealed class UpdateBnbListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}", async (Guid listingId, Request request, ISender sender) =>
        {
            Result result = await sender.Send(new UpdateBnbListingCommand(
                listingId,
                request.Name,
                request.Description,
                request.MaxGuests,
                request.BedroomCount,
                request.BathroomCount,
                request.CheckInTime,
                request.CheckOutTime,
                request.CancellationPolicy));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdateListing)
        .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public string Name { get; init; }
        public string Description { get; init; }
        public int MaxGuests { get; init; }
        public int BedroomCount { get; init; }
        public int BathroomCount { get; init; }
        public string CheckInTime { get; init; }
        public string CheckOutTime { get; init; }
        public int CancellationPolicy { get; init; }
    }
}
