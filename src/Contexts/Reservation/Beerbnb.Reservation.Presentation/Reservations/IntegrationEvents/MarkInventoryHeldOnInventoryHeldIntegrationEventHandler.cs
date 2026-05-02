using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Application.Reservations.MarkInventoryHeld;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Reservations.IntegrationEvents;

internal sealed class MarkInventoryHeldOnInventoryHeldIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<InventoryHeldIntegrationEvent>
{
    public override async Task Handle(
        InventoryHeldIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new MarkInventoryHeldCommand(integrationEvent.ReservationId, integrationEvent.HoldId),
            cancellationToken);
    }
}
