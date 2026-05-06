using Beerbnb.BreweryOperations.Application.Breweries.UpdatePourPrice;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Ingress.Breweries;

internal sealed class UpdatePourPrice : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("breweries/{breweryId:guid}/beers/{beerId:guid}/pour-price", async (
            Guid breweryId,
            Guid beerId,
            Request request,
            ICommandHandler<UpdatePourPriceCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var newPourPrice = Money.Create(request.PriceAmount, Currency.FromCode(request.CurrencyCode));

            Result result = await handler.Handle(new UpdatePourPriceCommand(
                breweryId,
                beerId,
                newPourPrice),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BreweryOperationsUpdatePourPriceForBeer.Code)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public decimal PriceAmount { get; init; }

        public string CurrencyCode { get; init; } = string.Empty;    }
}