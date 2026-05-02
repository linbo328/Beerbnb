using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Application.Reservations.CancelReservation;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Reservations.IntegrationEvents;

internal sealed class CancelReservationOnBrewCapacityRejectedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<BrewCapacityRejectedIntegrationEvent>
{
    public override async Task Handle(
        BrewCapacityRejectedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new CancelReservationCommand(integrationEvent.ReservationId, null, integrationEvent.Reason),
            cancellationToken);
    }
}
