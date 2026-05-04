using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using MediatR;

namespace Beerbnb.PropertyManagement.Presentation.BnbOwners;

internal sealed class BnbOwnerProfileUpdatedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserProfileUpdatedIntegrationEvent>
{
    public override async Task Handle(
        UserProfileUpdatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new Application.BnbOwners.UpdateBnbOwner.UpdateBnbOwnerCommand(
                integrationEvent.UserId,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
