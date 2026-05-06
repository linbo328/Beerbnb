using Beerbnb.BreweryOperations.Application.Breweries.AddBeerToBrewery;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Ingress.Breweries;

internal sealed class AddBeerToBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("breweries/{breweryId:guid}/beers", async (
            Guid breweryId,
            Request request,
            ICommandHandler<AddBeerToBreweryCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var pourPrice = Money.Create(request.PriceAmount, Currency.FromCode(request.CurrencyCode));

            Result result = await handler.Handle(new AddBeerToBreweryCommand(
                breweryId,
                request.BeerId,
                request.PourSize,
                pourPrice),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BreweryOperationsAddBeerToBrewery.Code)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public Guid BeerId { get; init; }

        public PourSize PourSize { get; init; }

        public decimal PriceAmount { get; init; }

        public string CurrencyCode { get; init; } = string.Empty;    }
}