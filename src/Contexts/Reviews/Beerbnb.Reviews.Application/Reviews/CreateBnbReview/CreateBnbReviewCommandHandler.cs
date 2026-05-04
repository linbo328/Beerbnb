using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reviews.Application.Abstractions.Data;
using Beerbnb.Reviews.Domain.Reviews;

namespace Beerbnb.Reviews.Application.Reviews.CreateBnbReview;

internal sealed class CreateBnbReviewCommandHandler(
    IReviewRepository reviewRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateBnbReviewCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateBnbReviewCommand command, CancellationToken cancellationToken)
    {
        Rating overallRating = new(command.OverallRating);

        Rating? cleanlinessRating = command.CleanlinessRating is not null ? new(command.CleanlinessRating.Value) : null;
        Rating? accuracyRating = command.AccuracyRating is not null ? new(command.AccuracyRating.Value) : null;
        Rating? communicationRating = command.CommunicationRating is not null ? new(command.CommunicationRating.Value) : null;
        Rating? locationRating = command.LocationRating is not null ? new(command.LocationRating.Value) : null;
        Rating? checkInRating = command.CheckInRating is not null ? new(command.CheckInRating.Value) : null;
        Rating? valueRating = command.ValueRating is not null ? new(command.ValueRating.Value) : null;

        Review review = Review.CreateBnbReview(
            command.AuthorId,
            command.ListingId,
            command.BookingId,
            overallRating,
            cleanlinessRating,
            accuracyRating,
            communicationRating,
            locationRating,
            checkInRating,
            valueRating,
            command.Comment);

        reviewRepository.Insert(review);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}
