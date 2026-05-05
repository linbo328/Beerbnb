using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.GetReview;
using Beerbnb.Reviews.Application.Reviews.GetReviewsBySubject;
using Beerbnb.Reviews.Domain.Reviews;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Beerbnb.Reviews.Presentation.Reviews;

internal sealed class GetReviewsBySubject : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("reviews/subject/{subjectId:guid}", async (
            Guid subjectId,
            string subjectType,
            ISender sender) =>
        {
            if (!Enum.TryParse<ReviewSubjectType>(subjectType, ignoreCase: true, out var parsedSubjectType))
            {
                return Results.BadRequest("Invalid subject type. Use 'Listing' or 'Brewery'.");
            }

            Result<IReadOnlyCollection<ReviewResponse>> result = await sender.Send(
                new GetReviewsBySubjectQuery(subjectId, parsedSubjectType));

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetReviewsBySubject)
        .WithTags(Tags.Reviews);
    }
}
