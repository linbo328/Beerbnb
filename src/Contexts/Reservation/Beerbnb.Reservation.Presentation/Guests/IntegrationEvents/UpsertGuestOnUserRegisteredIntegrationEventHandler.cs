using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserRegistered;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Guests.IntegrationEvents;

internal sealed class UpsertGuestOnUserRegisteredIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserRegisteredIntegrationEvent>
{
    public override async Task Handle(
        UserRegisteredIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        if (integrationEvent.IsBnbOwner)
        {
            return;
        }

        await sender.Send(
            new UpsertGuestOnUserRegisteredCommand(
                integrationEvent.UserId,
                integrationEvent.Email,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
