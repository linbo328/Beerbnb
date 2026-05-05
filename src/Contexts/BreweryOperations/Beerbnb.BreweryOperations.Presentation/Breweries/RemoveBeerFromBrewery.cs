using Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Breweries;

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
        .RequireAuthorization(Permissions.RemoveBeerFromBrewery)
        .WithTags(Tags.Breweries);
    }
}