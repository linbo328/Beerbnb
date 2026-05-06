using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Identity.Integration;
using Beerbnb.PropertyManagement.Application.BnbOwners.UpdateBnbOwner;

namespace Beerbnb.PropertyManagement.Presentation.IntegrationEventHandlers.BnbOwner;

internal sealed class UpdateBnbOwnerOnUserProfileUpdatedIntegrationEventHandler(
    ICommandHandler<UpdateBnbOwnerCommand> handler)
    : IntegrationEventHandler<UserProfileUpdatedIntegrationEvent>
{
    public override async Task Handle(
        UserProfileUpdatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await handler.Handle(
            new UpdateBnbOwnerCommand(
                integrationEvent.UserId,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
