using Beerbnb.BreweryOperations.Application.Beers.ChangeBeerAvailability;
using Beerbnb.BreweryOperations.Domain.Beers;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Ingress.Endpoints;
using Beerbnb.Common.Ingress.Results;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.BreweryOperations.Ingress.Beers;

internal sealed class ChangeBeerAvailability : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPatch("beers/{beerId:guid}/availability", async (
            Guid beerId,
            Request request,
            ICommandHandler<ChangeBeerAvailabilityCommand> handler,
            CancellationToken cancellationToken) =>
        {
            Result result = await handler.Handle(new ChangeBeerAvailabilityCommand(
                beerId,
                request.AvailabilityStatus),
                cancellationToken);

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permission.BreweryOperationsChangeBeerAvailability.Code)
        .WithTags(Tags.Beers);
    }

    internal sealed class Request
    {
        public AvailabilityStatus AvailabilityStatus { get; init; }
    }
}