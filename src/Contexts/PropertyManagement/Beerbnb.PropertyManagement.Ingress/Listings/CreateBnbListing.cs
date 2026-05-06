using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Beerbnb.PropertyManagement.Application.Listings.CreateBnbListing;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Ingress.Listings;

internal sealed class CreateBnbListing : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("listings", async (
            Request request,
            ICommandHandler<CreateBnbListingCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateBnbListingCommand(
                request.SiteId,
                request.Name,
                request.Description,
                request.MaxGuests,
                request.BedroomCount,
                request.BathroomCount,
                request.BasePriceAmount,
                request.BasePriceCurrency,
                request.CleaningFeeAmount,
                request.CleaningFeeCurrency,
                request.CheckInHour,
                request.CheckInMinute,
                request.CheckOutHour,
                request.CheckOutMinute,
                request.CancellationPolicy),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.PropertyManagementCreateBnbListing.Code)
        .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public Guid SiteId { get; init; }
        public string Name { get; init; } = string.Empty;        public string Description { get; init; } = string.Empty;        public int MaxGuests { get; init; }
        public int BedroomCount { get; init; }
        public int BathroomCount { get; init; }
        public decimal BasePriceAmount { get; init; }
        public string BasePriceCurrency { get; init; } = string.Empty;        public decimal CleaningFeeAmount { get; init; }
        public string CleaningFeeCurrency { get; init; } = string.Empty;        public int CheckInHour { get; init; }
        public int CheckInMinute { get; init; }
        public int CheckOutHour { get; init; }
        public int CheckOutMinute { get; init; }
        public int CancellationPolicy { get; init; }
    }
}
