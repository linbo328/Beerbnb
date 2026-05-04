using Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;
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

internal sealed class AddBeerToBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("breweries/{breweryId:guid}/beers", async (Guid breweryId, Request request, ISender sender) =>
        {
            var pourPrice = Money.Create(request.PriceAmount, Currency.FromCode(request.CurrencyCode));

            Result result = await sender.Send(new AddBeerToBreweryCommand(
                new BreweryId(breweryId),
                new BeerId(request.BeerId),
                request.PourSize,
                pourPrice));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.AddBeerToBrewery)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public Guid BeerId { get; init; }

        public PourSize PourSize { get; init; }

        public decimal PriceAmount { get; init; }

        public string CurrencyCode { get; init; }
    }
}