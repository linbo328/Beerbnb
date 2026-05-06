using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Identity.Integration;
using Beerbnb.PropertyManagement.Application.BnbOwners.CreateBnbOwner;

namespace Beerbnb.PropertyManagement.Presentation.IntegrationEventHandlers.BnbOwner;

internal sealed class CreateBnbOwnerOnUserRegisteredIntegrationEventHandler(
    ICommandHandler<CreateBnbOwnerCommand> handler)
    : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(
        UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await handler.Handle(
            new CreateBnbOwnerCommand(
                integrationEvent.UserId,
                integrationEvent.Email,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
