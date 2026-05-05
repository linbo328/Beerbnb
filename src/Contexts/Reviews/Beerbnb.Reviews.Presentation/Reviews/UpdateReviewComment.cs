using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.UpdateReviewComment;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class UpdateReviewComment : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("reviews/{reviewId:guid}/comment", async (Guid reviewId, Request request, ISender sender) =>
        {
            Result result = await sender.Send(new UpdateReviewCommentCommand(reviewId, request.Comment));

            return result.Match(Results.NoContent, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.UpdateReview)
        .WithTags(Tags.Reviews);
    }

    internal sealed class Request
    {
        public string Comment { get; init; }
    }
}
