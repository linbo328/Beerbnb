using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reviews.Domain.Reviews;
using Beerbnb.Reviews.Integration;

namespace Beerbnb.Reviews.Application.Reviews.ReviewCreated;

internal sealed class ReviewCreatedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<ReviewCreatedDomainEvent>
{
    public override async Task Handle(
        ReviewCreatedDomainEvent domainEvent,
        CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new ReviewCreatedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReviewId,
                domainEvent.AuthorId,
                domainEvent.SubjectId,
                (int)domainEvent.SubjectType,
                domainEvent.BookingId,
                domainEvent.OverallRating),
            cancellationToken);
    }
}
