using Beerbnb.BreweryOperations.Application.Breweries.RemoveBeerFromBrewery;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.BreweryOperations.Domain.Breweries;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Breweries;

internal sealed class RemoveBeerFromBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("breweries/{breweryId:guid}/beers/{beerId:guid}", async (Guid breweryId, Guid beerId, ISender sender) =>
        {
            Result result = await sender.Send(new RemoveBeerFromBreweryCommand(
                new BreweryId(breweryId),
                new BeerId(beerId)));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.RemoveBeerFromBrewery)
        .WithTags(Tags.Breweries);
    }
}