using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.GetReview;
using Beerbnb.Reviews.Application.Reviews.GetReviewsByAuthor;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class GetReviewsByAuthor : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("reviews/author/{authorId:guid}", async (
            Guid authorId,
            IQueryHandler<GetReviewsByAuthorQuery, IReadOnlyCollection<ReviewResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            Result<IReadOnlyCollection<ReviewResponse>> result = await handler.Handle(
                new GetReviewsByAuthorQuery(authorId),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetReviewsByAuthor)
        .WithTags(Tags.Reviews);
    }
}
