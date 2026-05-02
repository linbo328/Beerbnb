using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Application.Reservations.MarkBrewCapacityHeld;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Reservations.IntegrationEvents;

internal sealed class MarkBrewCapacityHeldOnBrewCapacityHeldIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<BrewCapacityHeldIntegrationEvent>
{
    public override async Task Handle(
        BrewCapacityHeldIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new MarkBrewCapacityHeldCommand(integrationEvent.ReservationId, integrationEvent.BrewHoldId),
            cancellationToken);
    }
}
