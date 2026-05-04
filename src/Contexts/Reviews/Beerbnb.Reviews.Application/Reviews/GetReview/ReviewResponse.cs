namespace Beerbnb.Reviews.Application.Reviews.GetReview;

public sealed record ReviewResponse(
    Guid Id,
    Guid AuthorId,
    Guid SubjectId,
    int SubjectType,
    Guid? BookingId,
    int OverallRating,
    int? CleanlinessRating,
    int? AccuracyRating,
    int? CommunicationRating,
    int? LocationRating,
    int? CheckInRating,
    int? ValueRating,
    int? BeerQualityRating,
    int? BeerVarietyRating,
    int? BreweryAtmosphereRating,
    string Comment,
    DateTime CreatedOnUtc,
    DateTime? UpdatedOnUtc);
