using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.PropertyManagement.Application.Listings.UpdateBnbListing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Ingress.Listings;

internal sealed class UpdateBnbListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}", async (
            Guid listingId,
            Request request,
            ICommandHandler<UpdateBnbListingCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new UpdateBnbListingCommand(
                listingId,
                request.Name,
                request.Description,
                request.MaxGuests,
                request.BedroomCount,
                request.BathroomCount,
                request.CheckInTime,
                request.CheckOutTime,
                request.CancellationPolicy),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.PropertyManagementUpdateBnbListing.Code)
        .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;        public string Description { get; init; } = string.Empty;        public int MaxGuests { get; init; }
        public int BedroomCount { get; init; }
        public int BathroomCount { get; init; }
        public string CheckInTime { get; init; } = string.Empty;        public string CheckOutTime { get; init; } = string.Empty;        public int CancellationPolicy { get; init; }
    }
}
