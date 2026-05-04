using Beerbnb.BreweryOperations.Application.Breweries.UpdatePourPrice;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Breweries;

internal sealed class UpdatePourPrice : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("breweries/{breweryId:guid}/beers/{beerId:guid}/pour-price", async (Guid breweryId, Guid beerId, Request request, ISender sender) =>
        {
            var newPourPrice = Money.Create(request.PriceAmount, Currency.FromCode(request.CurrencyCode));

            Result result = await sender.Send(new UpdatePourPriceCommand(
                new BreweryId(breweryId),
                new BeerId(beerId),
                newPourPrice));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdatePourPrice)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public decimal PriceAmount { get; init; }

        public string CurrencyCode { get; init; }
    }
}