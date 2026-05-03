using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Payment.Infrastructure.Payments.PublishIntegrationEvents;

internal sealed class PaymentCapturedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<PaymentCapturedDomainEvent>
{
    public override async Task Handle(PaymentCapturedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new PaymentCapturedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.PaymentTransactionId,
                domainEvent.CapturedAmount),
            cancellationToken);
    }
}
