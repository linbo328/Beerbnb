using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.PropertyManagement.Application.Listings.ChangeBnbListingPrice;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Presentation.Listings;

internal sealed class ChangeBnbListingPrice : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}/price", async (Guid listingId, Request request, ISender sender) =>
        {
            Result result = await sender.Send(new ChangeBnbListingPriceCommand(
                listingId,
                request.BasePricePerNight,
                request.Currency,
                request.CleaningFee));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.ChangeListingPrice)
        .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public decimal BasePricePerNight { get; init; }
        public string Currency { get; init; }
        public decimal CleaningFee { get; init; }
    }
}
