using Beerbnb.Common.Application.Messaging;

namespace Beerbnb.Reviews.Application.Reviews.UpdateReviewComment;

public sealed record UpdateReviewCommentCommand(Guid ReviewId, string Comment) : ICommand;
