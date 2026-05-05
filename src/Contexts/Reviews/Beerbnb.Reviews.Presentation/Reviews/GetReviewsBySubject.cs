using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Common.Presentation.Endpoints;
using Beerbnb.Common.Presentation.Results;
using Beerbnb.Reviews.Application.Reviews.GetReview;
using Beerbnb.Reviews.Application.Reviews.GetReviewsBySubject;
using Beerbnb.Reviews.Domain.Reviews;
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
            IQueryHandler<GetReviewsBySubjectQuery, IReadOnlyCollection<ReviewResponse>> handler,
            CancellationToken cancellationToken) =>
        {
            if (!Enum.TryParse<ReviewSubjectType>(subjectType, ignoreCase: true, out var parsedSubjectType))
            {
                return Results.BadRequest("Invalid subject type. Use 'Listing' or 'Brewery'.");
            }

            Result<IReadOnlyCollection<ReviewResponse>> result = await handler.Handle(
                new GetReviewsBySubjectQuery(subjectId, parsedSubjectType),
                cancellationToken);

            return result.Match(Results.Ok, ApiResults.Problem);
        })
        .RequireAuthorization(Permissions.GetReviewsBySubject)
        .WithTags(Tags.Reviews);
    }
}
