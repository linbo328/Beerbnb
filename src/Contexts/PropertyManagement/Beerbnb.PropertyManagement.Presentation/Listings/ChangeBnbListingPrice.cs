using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.PropertyManagement.Application.Listings.ChangeBnbListingPrice;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.PropertyManagement.Presentation.Listings;

internal sealed class ChangeBnbListingPrice : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("listings/{listingId:guid}/price", async (
            Guid listingId,
            Request request,
            ICommandHandler<ChangeBnbListingPriceCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new ChangeBnbListingPriceCommand(
                listingId,
                request.BasePricePerNight,
                request.Currency,
                request.CleaningFee),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.ChangeListingPrice)
        .WithTags(Tags.Listings);
    }

    internal sealed class Request
    {
        public decimal BasePricePerNight { get; init; }
        public string Currency { get; init; } = string.Empty;        public decimal CleaningFee { get; init; }
    }
}
