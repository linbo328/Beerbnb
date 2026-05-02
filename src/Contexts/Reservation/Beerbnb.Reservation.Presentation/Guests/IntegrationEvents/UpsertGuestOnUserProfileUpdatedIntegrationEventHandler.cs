using Beerbnb.Common.Application.EventBus;
using Beerbnb.Identity.Integration;
using Beerbnb.Reservation.Application.Guests.UpsertGuestOnUserProfileUpdated;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Guests.IntegrationEvents;

internal sealed class UpsertGuestOnUserProfileUpdatedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<UserProfileUpdatedIntegrationEvent>
{
    public override async Task Handle(
        UserProfileUpdatedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new UpsertGuestOnUserProfileUpdatedCommand(
                integrationEvent.UserId,
                integrationEvent.FirstName,
                integrationEvent.LastName),
            cancellationToken);
    }
}
