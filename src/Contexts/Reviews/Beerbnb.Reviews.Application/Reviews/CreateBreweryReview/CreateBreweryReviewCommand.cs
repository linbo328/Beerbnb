using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reviews.Application.Reviews.CreateBreweryReview;

public sealed record CreateBreweryReviewCommand(
    Guid AuthorId,
    Guid BreweryId,
    int OverallRating,
    int? BeerQualityRating,
    int? BeerVarietyRating,
    int? BreweryAtmosphereRating,
    int? ValueRating,
    string Comment) : ICommand<Guid>;
