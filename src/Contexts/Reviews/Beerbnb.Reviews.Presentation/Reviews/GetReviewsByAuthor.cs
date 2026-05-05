using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.GetReview;
using Beerbnb.Reviews.Application.Reviews.GetReviewsByAuthor;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class GetReviewsByAuthor : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("reviews/author/{authorId:guid}", async (Guid authorId, ISender sender) =>
        {
            Result<IReadOnlyCollection<ReviewResponse>> result = await sender.Send(
                new GetReviewsByAuthorQuery(authorId));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetReviewsByAuthor)
        .WithTags(Tags.Reviews);
    }
}
