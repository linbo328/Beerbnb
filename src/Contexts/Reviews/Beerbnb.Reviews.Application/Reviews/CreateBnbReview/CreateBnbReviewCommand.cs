using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reviews.Application.Reviews.CreateBnbReview;

public sealed record CreateBnbReviewCommand(
    Guid AuthorId,
    Guid ListingId,
    Guid BookingId,
    int OverallRating,
    int? CleanlinessRating,
    int? AccuracyRating,
    int? CommunicationRating,
    int? LocationRating,
    int? CheckInRating,
    int? ValueRating,
    string Comment) : ICommand<Guid>;
