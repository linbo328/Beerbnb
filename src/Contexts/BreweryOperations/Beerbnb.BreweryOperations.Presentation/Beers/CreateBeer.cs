using Beerbnb.BreweryOperations.Application.Beers.CreateBeer;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Beers;

internal sealed class CreateBeer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("beers", async (Request request, ISender sender) =>
        {
            Result<BeerId> result = await sender.Send(new CreateBeerCommand(
                request.Name,
                request.Style,
                request.Origin,
                request.Brewery,
                request.Abv,
                request.Ibu,
                request.Description));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.AddBeer)
        .WithTags(Tags.Beers);
    }

    internal sealed class Request
    {
        public string Name { get; init; }

        public BeerStyle Style { get; init; }

        public BeerOrigin Origin { get; init; }

        public string? Brewery { get; init; }

        public decimal Abv { get; init; }

        public int Ibu { get; init; }

        public string Description { get; init; }
    }
}