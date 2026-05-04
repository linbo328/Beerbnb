using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reviews.Application.Reviews.GetReview;

namespace Beerbnb.Reviews.Application.Reviews.GetReviewsByAuthor;

public sealed record GetReviewsByAuthorQuery(Guid AuthorId)
    : IQuery<IReadOnlyCollection<ReviewResponse>>;
