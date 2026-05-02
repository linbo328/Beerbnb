using Beerbnb.Common.Application.EventBus;
using Beerbnb.Reservation.Application.Reservations.ConfirmReservation;
using Beerbnb.Reservation.Integration;
using MediatR;

namespace Beerbnb.Reservation.Presentation.Reservations.IntegrationEvents;

internal sealed class ConfirmReservationOnPaymentCapturedIntegrationEventHandler(ISender sender)
    : IntegrationEventHandler<PaymentCapturedIntegrationEvent>
{
    public override async Task Handle(
        PaymentCapturedIntegrationEvent integrationEvent,
        CancellationToken cancellationToken = default)
    {
        await sender.Send(
            new ConfirmReservationCommand(
                integrationEvent.ReservationId,
                integrationEvent.PaymentId,
                integrationEvent.CapturedAmount),
            cancellationToken);
    }
}
