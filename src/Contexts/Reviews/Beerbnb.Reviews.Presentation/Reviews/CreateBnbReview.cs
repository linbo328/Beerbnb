using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.CreateBnbReview;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class CreateBnbReview : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("reviews/bnb", async (
            Request request,
            ICommandHandler<CreateBnbReviewCommand, Guid> handler,
            CancellationToken cancellationToken) =>
        {
            Result<Guid> result = await handler.Handle(new CreateBnbReviewCommand(
                request.AuthorId,
                request.ListingId,
                request.BookingId,
                request.OverallRating,
                request.CleanlinessRating,
                request.AccuracyRating,
                request.CommunicationRating,
                request.LocationRating,
                request.CheckInRating,
                request.ValueRating,
                request.Comment),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.CreateBnbReview)
        .WithTags(Tags.Reviews);
    }

    internal sealed class Request
    {
        public Guid AuthorId { get; init; }
        public Guid ListingId { get; init; }
        public Guid BookingId { get; init; }
        public int OverallRating { get; init; }
        public int? CleanlinessRating { get; init; }
        public int? AccuracyRating { get; init; }
        public int? CommunicationRating { get; init; }
        public int? LocationRating { get; init; }
        public int? CheckInRating { get; init; }
        public int? ValueRating { get; init; }
        public string Comment { get; init; } = string.Empty;    }
}
