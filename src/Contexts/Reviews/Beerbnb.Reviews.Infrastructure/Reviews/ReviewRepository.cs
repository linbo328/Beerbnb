using Beerbnb.Reviews.Domain.Reviews;
using Beerbnb.Reviews.Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Beerbnb.Reviews.Infrastructure.Reviews;

internal sealed class ReviewRepository(ReviewsDbContext context) : IReviewRepository
{
    public async Task<Review?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Reviews.SingleOrDefaultAsync(r => r.Id == id, cancellationToken);
    }

    public async Task<IReadOnlyCollection<Review>> GetBySubjectAsync(
        Guid subjectId,
        ReviewSubjectType subjectType,
        CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Where(r => r.SubjectId == subjectId && r.SubjectType == subjectType)
            .OrderByDescending(r => r.CreatedOnUtc)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyCollection<Review>> GetByAuthorAsync(
        Guid authorId,
        CancellationToken cancellationToken = default)
    {
        return await context.Reviews
            .Where(r => r.AuthorId == authorId)
            .OrderByDescending(r => r.CreatedOnUtc)
            .ToListAsync(cancellationToken);
    }

    public void Insert(Review review)
    {
        context.Reviews.Add(review);
    }
}
