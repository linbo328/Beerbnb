using Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Ingress.Breweries;

internal sealed class RemoveBeerFromBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("breweries/{breweryId:guid}/beers/{beerId:guid}", async (
            Guid breweryId,
            Guid beerId,
            ICommandHandler<RemoveBeerFromBreweryCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new RemoveBeerFromBreweryCommand(
                breweryId,
                beerId),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BreweryOperationsRemoveBeerFromBrewery.Code)
        .WithTags(Tags.Breweries);
    }
}