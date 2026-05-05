using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Exceptions;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Common.Domain;
using Beerbnb.Identity.Application.Users.GetUser;
using Beerbnb.Identity.Domain.Users;
using Beerbnb.Identity.Integration;

namespace Beerbnb.Identity.Application.Users.RegisterUser;

internal sealed class UserRegisteredDomainEventHandler(IQueryHandler<GetUserQuery, UserResponse> handler, IEventBus eventBus)
    : DomainEventHandler<UserRegisteredDomainEvent>
{
    public override async Task Handle(UserRegisteredDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        Result<UserResponse> result = await handler.Handle(new GetUserQuery(domainEvent.UserId), cancellationToken);

        if (result.IsFailure)
        {
            throw new BeerbnbException(nameof(GetUserQuery), result.Error);
        }

        await eventBus.PublishAsync(
            new UserRegisteredIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                result.Value.Id,
                result.Value.Email,
                result.Value.FirstName,
                result.Value.LastName,
                result.Value.IsBnbOwner),
            cancellationToken);
    }
}
