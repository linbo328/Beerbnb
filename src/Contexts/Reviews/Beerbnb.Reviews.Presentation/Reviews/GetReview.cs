using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.GetReview;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class GetReview : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("reviews/{reviewId:guid}", async (Guid reviewId, ISender sender) =>
        {
            Result<ReviewResponse> result = await sender.Send(new GetReviewQuery(reviewId));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetReview)
        .WithTags(Tags.Reviews);
    }
}
