using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.CreateBreweryReview;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class CreateBreweryReview : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("reviews/brewery", async (
            Request request,
            ICommandHandler<CreateBreweryReviewCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateBreweryReviewCommand(
                request.AuthorId,
                request.BreweryId,
                request.OverallRating,
                request.BeerQualityRating,
                request.BeerVarietyRating,
                request.BreweryAtmosphereRating,
                request.ValueRating,
                request.Comment),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.CreateBreweryReview)
        .WithTags(Tags.Reviews);
    }

    internal sealed class Request
    {
        public Guid AuthorId { get; init; }
        public Guid BreweryId { get; init; }
        public int OverallRating { get; init; }
        public int? BeerQualityRating { get; init; }
        public int? BeerVarietyRating { get; init; }
        public int? BreweryAtmosphereRating { get; init; }
        public int? ValueRating { get; init; }
        public string Comment { get; init; } = string.Empty;    }
}
