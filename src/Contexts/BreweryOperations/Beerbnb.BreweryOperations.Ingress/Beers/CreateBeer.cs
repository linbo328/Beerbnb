using Beerbnb.BreweryOperations.Application.Beers.CreateBeer;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Ingress.Beers;

internal sealed class CreateBeer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("beers", async (
            Request request,
            ICommandHandler<CreateBeerCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateBeerCommand(
                request.Name,
                request.Style,
                request.Origin,
                request.Brewery,
                request.Abv,
                request.Ibu,
                request.Description),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BreweryOperationsCreateBeer.Code)
        .WithTags(Tags.Beers);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
        public BeerStyle Style { get; init; }

        public BeerOrigin Origin { get; init; }

        public string? Brewery { get; init; }

        public decimal Abv { get; init; }

        public int Ibu { get; init; }

        public string Description { get; init; } = string.Empty;    }
}