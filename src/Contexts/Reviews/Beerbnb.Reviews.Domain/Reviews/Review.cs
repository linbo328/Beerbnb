using Beerbnb.Common.Domain;

namespace Beerbnb.Reviews.Domain.Reviews;

public sealed class Review : AggregateRoot<ReviewId>
{
    private Review()
    {
    }

    public Guid AuthorId { get; private set; }
    public Guid SubjectId { get; private set; }
    public ReviewSubjectType SubjectType { get; private set; }
    public Guid? BookingId { get; private set; }
    public Rating OverallRating { get; private set; } = null!;
    public Rating? CleanlinessRating { get; private set; }
    public Rating? AccuracyRating { get; private set; }
    public Rating? CommunicationRating { get; private set; }
    public Rating? LocationRating { get; private set; }
    public Rating? CheckInRating { get; private set; }
    public Rating? ValueRating { get; private set; }
    public Rating? BeerQualityRating { get; private set; }
    public Rating? BeerVarietyRating { get; private set; }
    public Rating? BreweryAtmosphereRating { get; private set; }
    public string Comment { get; private set; } = string.Empty;
    public DateTime CreatedOnUtc { get; private set; }
    public DateTime? UpdatedOnUtc { get; private set; }

    public static Review CreateBnbReview(
        Guid authorId,
        Guid listingId,
        Guid bookingId,
        Rating overallRating,
        Rating? cleanlinessRating,
        Rating? accuracyRating,
        Rating? communicationRating,
        Rating? locationRating,
        Rating? checkInRating,
        Rating? valueRating,
        string comment)
    {
        var review = new Review
        {
            Id = new ReviewId(Guid.NewGuid()),
            AuthorId = authorId,
            SubjectId = listingId,
            SubjectType = ReviewSubjectType.Listing,
            BookingId = bookingId,
            OverallRating = overallRating,
            CleanlinessRating = cleanlinessRating,
            AccuracyRating = accuracyRating,
            CommunicationRating = communicationRating,
            LocationRating = locationRating,
            CheckInRating = checkInRating,
            ValueRating = valueRating,
            Comment = comment,
            CreatedOnUtc = DateTime.UtcNow
        };

        review.Raise(new ReviewCreatedDomainEvent(
            review.Id.Value, authorId, listingId, ReviewSubjectType.Listing, bookingId, overallRating.Value));

        return review;
    }

    public static Review CreateBreweryReview(
        Guid authorId,
        Guid breweryId,
        Rating overallRating,
        Rating? beerQualityRating,
        Rating? beerVarietyRating,
        Rating? breweryAtmosphereRating,
        Rating? valueRating,
        string comment)
    {
        var review = new Review
        {
            Id = new ReviewId(Guid.NewGuid()),
            AuthorId = authorId,
            SubjectId = breweryId,
            SubjectType = ReviewSubjectType.Brewery,
            OverallRating = overallRating,
            BeerQualityRating = beerQualityRating,
            BeerVarietyRating = beerVarietyRating,
            BreweryAtmosphereRating = breweryAtmosphereRating,
            ValueRating = valueRating,
            Comment = comment,
            CreatedOnUtc = DateTime.UtcNow
        };

        review.Raise(new ReviewCreatedDomainEvent(
            review.Id.Value, authorId, breweryId, ReviewSubjectType.Brewery, null, overallRating.Value));

        return review;
    }

    public void UpdateComment(string newComment)
    {
        Comment = newComment;
        UpdatedOnUtc = DateTime.UtcNow;
    }
}