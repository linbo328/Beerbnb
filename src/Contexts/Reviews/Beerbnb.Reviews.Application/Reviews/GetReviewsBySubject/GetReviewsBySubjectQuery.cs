using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reviews.Domain.Reviews;

namespace Beerbnb.Reviews.Application.Reviews.GetReviewsBySubject;

public sealed record GetReviewsBySubjectQuery(Guid SubjectId, ReviewSubjectType SubjectType)
    : IQuery<IReadOnlyCollection<GetReview.ReviewResponse>>;
