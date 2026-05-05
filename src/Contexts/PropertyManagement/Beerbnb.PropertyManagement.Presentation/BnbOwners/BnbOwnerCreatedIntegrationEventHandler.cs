using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using MediatR;

namespace Beerbnb.PropertyManagement.Presentation.BnbOwners;

internal sealed class BnbOwnerCreatedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(
        UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new Application.BnbOwners.CreateBnbOwner.CreateBnbOwnerCommand(
                integrationEvent.UserId,
                integrationEvent.Email,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
