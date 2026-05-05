using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reviews.Application.Abstractions.Data;
using Beerbnb.Reviews.Domain.Reviews;

namespace Beerbnb.Reviews.Application.Reviews.CreateBreweryReview;

internal sealed class CreateBreweryReviewCommandHandler(
    IReviewRepository reviewRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<CreateBreweryReviewCommand, Guid>
{
    public async Task<Result<Guid>> Handle(CreateBreweryReviewCommand command, CancellationToken cancellationToken)
    {
        Rating overallRating = new(command.OverallRating);

        Rating? beerQualityRating = command.BeerQualityRating is not null ? new(command.BeerQualityRating.Value) : null;
        Rating? beerVarietyRating = command.BeerVarietyRating is not null ? new(command.BeerVarietyRating.Value) : null;
        Rating? breweryAtmosphereRating = command.BreweryAtmosphereRating is not null ? new(command.BreweryAtmosphereRating.Value) : null;
        Rating? valueRating = command.ValueRating is not null ? new(command.ValueRating.Value) : null;

        Review review = Review.CreateBreweryReview(
            command.AuthorId,
            command.BreweryId,
            overallRating,
            beerQualityRating,
            beerVarietyRating,
            breweryAtmosphereRating,
            valueRating,
            command.Comment);

        reviewRepository.Insert(review);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return review.Id;
    }
}
