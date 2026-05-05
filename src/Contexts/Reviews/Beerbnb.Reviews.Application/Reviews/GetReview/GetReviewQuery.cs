using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reviews.Application.Reviews.GetReview;

public sealed record GetReviewQuery(Guid ReviewId) : IQuery<ReviewResponse>;
