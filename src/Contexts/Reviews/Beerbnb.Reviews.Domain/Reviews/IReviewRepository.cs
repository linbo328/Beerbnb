namespace Beerbnb.Reviews.Domain.Reviews;

public interface IReviewRepository
{
    Task<Review?> GetByIdAsync(ReviewId id, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Review>> GetBySubjectAsync(Guid subjectId, ReviewSubjectType subjectType, CancellationToken cancellationToken = default);
    Task<IReadOnlyCollection<Review>> GetByAuthorAsync(Guid authorId, CancellationToken cancellationToken = default);
    void Insert(Review review);
}