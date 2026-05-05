using Beerbnb.Common.Domain;

namespace Beerbnb.Reviews.Domain.Reviews;

public static class ReviewErrors
{
    public static Error NotFound(Guid reviewId) =>
        Error.NotFound("Review.NotFound", $"The Review with the identifier {reviewId} was not found");
}
