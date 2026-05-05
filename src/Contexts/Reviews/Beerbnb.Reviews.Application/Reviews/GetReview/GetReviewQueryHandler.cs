using System.Data.Common;
using Beerbnb.Common.Application.Data;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reviews.Domain.Reviews;
using Dapper;

namespace Beerbnb.Reviews.Application.Reviews.GetReview;

internal sealed class GetReviewQueryHandler(IDbConnectionFactory dbConnectionFactory)
    : IQueryHandler<GetReviewQuery, ReviewResponse>
{
    public async Task<Result<ReviewResponse>> Handle(GetReviewQuery request, CancellationToken cancellationToken)
    {
        await using DbConnection connection = await dbConnectionFactory.OpenConnectionAsync();

        const string sql =
            $"""
             SELECT
                 id AS {nameof(ReviewResponse.Id)},
                 author_id AS {nameof(ReviewResponse.AuthorId)},
                 subject_id AS {nameof(ReviewResponse.SubjectId)},
                 subject_type AS {nameof(ReviewResponse.SubjectType)},
                 booking_id AS {nameof(ReviewResponse.BookingId)},
                 overall_rating AS {nameof(ReviewResponse.OverallRating)},
                 cleanliness_rating AS {nameof(ReviewResponse.CleanlinessRating)},
                 accuracy_rating AS {nameof(ReviewResponse.AccuracyRating)},
                 communication_rating AS {nameof(ReviewResponse.CommunicationRating)},
                 location_rating AS {nameof(ReviewResponse.LocationRating)},
                 check_in_rating AS {nameof(ReviewResponse.CheckInRating)},
                 value_rating AS {nameof(ReviewResponse.ValueRating)},
                 beer_quality_rating AS {nameof(ReviewResponse.BeerQualityRating)},
                 beer_variety_rating AS {nameof(ReviewResponse.BeerVarietyRating)},
                 brewery_atmosphere_rating AS {nameof(ReviewResponse.BreweryAtmosphereRating)},
                 comment AS {nameof(ReviewResponse.Comment)},
                 created_on_utc AS {nameof(ReviewResponse.CreatedOnUtc)},
                 updated_on_utc AS {nameof(ReviewResponse.UpdatedOnUtc)}
             FROM reviews.reviews
             WHERE id = @ReviewId
             """;

        ReviewResponse? review = await connection.QuerySingleOrDefaultAsync<ReviewResponse>(sql, request);

        if (review is null)
        {
            return Result.Failure<ReviewResponse>(ReviewErrors.NotFound(request.ReviewId));
        }

        return review;
    }
}
