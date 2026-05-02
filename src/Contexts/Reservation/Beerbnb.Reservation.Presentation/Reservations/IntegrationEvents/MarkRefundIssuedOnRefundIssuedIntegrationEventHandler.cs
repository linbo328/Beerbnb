using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Application.Reservations.MarkRefundIssued;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Reservations.IntegrationEvents;

internal sealed class MarkRefundIssuedOnRefundIssuedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<RefundIssuedIntegrationEvent>
{
    public override async Task Handle(
        RefundIssuedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new MarkRefundIssuedCommand(integrationEvent.ReservationId, integrationEvent.Amount),
            cancellationToken);
    }
}
