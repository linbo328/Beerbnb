using Beerbnb.BreweryOperations.Application.Breweries.UpdateBrewery;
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

internal sealed class UpdateBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("breweries/{breweryId:guid}", async (Guid breweryId, Request request, ISender sender) =>
        {
            var tastingRoomHours = new TimeRange(
                new Time(request.OpenHour, request.OpenMinute),
                new Time(request.CloseHour, request.CloseMinute));

            Result result = await sender.Send(new UpdateBreweryCommand(
                new BreweryId(breweryId),
                request.Name,
                request.Description,
                tastingRoomHours));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdateBrewery)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public string Name { get; init; }

        public string Description { get; init; }

        public int OpenHour { get; init; }

        public int OpenMinute { get; init; }

        public int CloseHour { get; init; }

        public int CloseMinute { get; init; }
    }
}