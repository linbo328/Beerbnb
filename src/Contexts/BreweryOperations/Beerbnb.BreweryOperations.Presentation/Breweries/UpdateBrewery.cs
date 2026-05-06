using Beerbnb.BreweryOperations.Application.Breweries.UpdateBrewery;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Breweries;

internal sealed class UpdateBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("breweries/{breweryId:guid}", async (
            Guid breweryId,
            Request request,
            ICommandHandler<UpdateBreweryCommand> handler,
            CancellationToken cancellationToken) =>
        {
            var tastingRoomHours = new TimeRange(
                new Time(request.OpenHour, request.OpenMinute),
                new Time(request.CloseHour, request.CloseMinute));

            Result result = await handler.Handle(new UpdateBreweryCommand(
                breweryId,
                request.Name,
                request.Description,
                tastingRoomHours),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdateBrewery)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int OpenHour { get; init; }

        public int OpenMinute { get; init; }

        public int CloseHour { get; init; }

        public int CloseMinute { get; init; }
    }
}