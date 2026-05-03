using Beerbnb.Common.Application.EventBus;
using Beerbnb.Common.Application.Messaging;
using Beerbnb.Reservation.Integration;

namespace Beerbnb.Payment.Infrastructure.Payments.PublishIntegrationEvents;

internal sealed class PaymentFailedDomainEventHandler(IEventBus eventBus)
    : DomainEventHandler<PaymentFailedDomainEvent>
{
    public override async Task Handle(PaymentFailedDomainEvent domainEvent, CancellationToken cancellationToken = default)
    {
        await eventBus.PublishAsync(
            new PaymentFailedIntegrationEvent(
                domainEvent.Id,
                domainEvent.OccurredOnUtc,
                domainEvent.ReservationId,
                domainEvent.Reason),
            cancellationToken);
    }
}
