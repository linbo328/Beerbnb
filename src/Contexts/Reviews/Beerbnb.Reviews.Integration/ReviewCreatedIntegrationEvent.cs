using Beerbnb.Common.Application.EventBus;

namespace Beerbnb.Reviews.Integration;

public sealed class ReviewCreatedIntegrationEvent : IntegrationEvent
{
    public ReviewCreatedIntegrationEvent(
        Guid id,
        DateTime occurredOnUtc,
        Guid reviewId,
        Guid authorId,
        Guid subjectId,
        int subjectType,
        Guid? bookingId,
        int overallRating)
        : base(id, occurredOnUtc)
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
    public int SubjectType { get; init; }
    public Guid? BookingId { get; init; }
    public int OverallRating { get; init; }
}
