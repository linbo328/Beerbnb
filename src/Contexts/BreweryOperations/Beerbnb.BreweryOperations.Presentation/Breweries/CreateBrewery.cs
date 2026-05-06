using Beerbnb.BreweryOperations.Application.Breweries.CreateBrewery;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Domain.ValueObjects;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Presentation.Breweries;

internal sealed class CreateBrewery : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("breweries", async (
            Request request,
            ICommandHandler<CreateBreweryCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            var tastingRoomHours = new TimeRange(
                new Time(request.OpenHour, request.OpenMinute),
                new Time(request.CloseHour, request.CloseMinute));

            Result<Guid> result = await handler.Handle(new CreateBreweryCommand(
                request.SiteId,
                request.Name,
                request.Description,
                tastingRoomHours),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.AddBrewery)
        .WithTags(Tags.Breweries);
    }

    internal sealed class Request
    {
        public Guid SiteId { get; init; }

        public string Name { get; init; } = string.Empty;
        public string Description { get; init; } = string.Empty;
        public int OpenHour { get; init; }

        public int OpenMinute { get; init; }

        public int CloseHour { get; init; }

        public int CloseMinute { get; init; }
    }
}