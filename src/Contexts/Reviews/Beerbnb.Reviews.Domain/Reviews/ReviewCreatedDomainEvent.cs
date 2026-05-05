using Beerbnb.Common.Domain;

namespace Beerbnb.Reviews.Domain.Reviews;

public sealed class ReviewCreatedDomainEvent : DomainEvent
{
    public ReviewCreatedDomainEvent(
        Guid reviewId, Guid authorId, Guid subjectId, ReviewSubjectType subjectType,
        Guid? bookingId, int overallRating)
    {
        ReviewId = reviewId;
        AuthorId = authorId;
        SubjectId = subjectId;
        SubjectType = subjectType;
        BookingId = bookingId;
        OverallRating = overallRating;
    }

    public Guid ReviewId { get; init; }
    public Guid AuthorId { get; init; }
    public Guid SubjectId { get; init; }
    public ReviewSubjectType SubjectType { get; init; }
    public Guid? BookingId { get; init; }
    public int OverallRating { get; init; }
}