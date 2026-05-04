using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Reviews.Application.Abstractions.Data;
using Beerbnb.Reviews.Domain.Reviews;

namespace Beerbnb.Reviews.Application.Reviews.UpdateReviewComment;

internal sealed class UpdateReviewCommentCommandHandler(
    IReviewRepository reviewRepository,
    IUnitOfWork unitOfWork) : ICommandHandler<UpdateReviewCommentCommand>
{
    public async Task<Result> Handle(UpdateReviewCommentCommand command, CancellationToken cancellationToken)
    {
        Review? review = await reviewRepository.GetByIdAsync(command.ReviewId, cancellationToken);

        if (review is null)
        {
            return Result.Failure(ReviewErrors.NotFound(command.ReviewId));
        }

        review.UpdateComment(command.Comment);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}
