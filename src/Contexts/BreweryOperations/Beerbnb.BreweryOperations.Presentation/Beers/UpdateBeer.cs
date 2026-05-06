using Beerbnb.BreweryOperations.Application.Beers.UpdateBeer;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Beers;

internal sealed class UpdateBeer : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("beers/{beerId:guid}", async (
            Guid beerId,
            Request request,
            ICommandHandler<UpdateBeerCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new UpdateBeerCommand(
                beerId,
                request.Name,
                request.Style,
                request.Abv,
                request.Ibu,
                request.Description),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdateBeer)
        .WithTags(Tags.Beers);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
        public BeerStyle Style { get; init; }

        public decimal Abv { get; init; }

        public int Ibu { get; init; }

        public string Description { get; init; } = string.Empty;    }
}